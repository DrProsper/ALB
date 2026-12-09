using ALB.AppModel.Models.AddressModels;
using ALB.AppModel.Services.Common;
using ALB.CommonLibrary;
using ALB.CommonLibrary.Extensions;
using ALB.DataModel;
using ALB.DataModel.AddressModels;
using ALB.DataModel.Data;
using ALB.DataModel.Localization;
using ALB.Resources;
using ALB.IdentityModel.Services;
using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Services.Addresses;

internal partial class AddressAppService
{
    private const string StreetTypeLock = nameof(AddressObjectType.StreetType);

    private async Task RequireStreetEditorAsync()
    {
        if (!DirectoryRights.Allows((await authentication.GetAuthenticationStateAsync()).User, DirectoryRights.EditAddress))
            throw new InvalidOperationException(DirectoryResources.DirectoryAccessDenied);
    }

    public async Task<ListData<StreetListRow>> GetStreetsAsync(Guid cityId, string? search, bool showDeleted,
        ListOptions options, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var languageId = langService.CurrentLanguageId;
        var streets = db.Streets.AsNoTracking().Where(s => s.CityId == cityId && (showDeleted || !s.IsDeleted));

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = DirectorySearch.ContainsPattern(search);
            streets = streets.Where(s => s.Names.Any(n => EF.Functions.ILike(n.Name, pattern, @"\")) ||
                s.StreetType != null && s.StreetType.Names.Any(n => EF.Functions.ILike(n.Name, pattern, @"\")));
        }

        var rows = streets.Select(s => new StreetListRow
        {
            Id = s.Id,
            Name = s.Names.Where(n => n.Name.Trim() != string.Empty)
                .OrderBy(n => n.LanguageId == languageId ? 0 : n.LanguageId == s.PrimaryLanguageId ? 1 : 2)
                .ThenBy(n => n.LanguageId).Select(n => n.Name).FirstOrDefault() ?? string.Empty,
            Type = s.StreetType == null ? null : s.StreetType.Names.Where(n => n.Name.Trim() != string.Empty)
                .OrderBy(n => n.LanguageId == languageId ? 0 : n.LanguageId == s.StreetType.PrimaryLanguageId ? 1 : 2)
                .ThenBy(n => n.LanguageId).Select(n => n.Name).FirstOrDefault(),
            IsDeleted = s.IsDeleted
        });
        var total = await rows.CountAsync(cancellationToken);
        var items = await rows.OrderBy(r => r.Name).ThenBy(r => r.Id).GetPage(options).ToListAsync(cancellationToken);
        return new ListData<StreetListRow> { Items = items, TotalItems = total };
    }

    public async Task<StreetDraft?> LoadStreetAsync(Guid cityId, Guid? streetId, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var city = await db.Cities.AsNoTracking().Include(c => c.Names)
            .SingleOrDefaultAsync(c => c.Id == cityId && !c.IsDeleted, cancellationToken);
        if (city is null) return null;

        var street = streetId is null ? null : await db.Streets.AsNoTracking().Include(s => s.Names)
            .SingleOrDefaultAsync(s => s.Id == streetId && s.CityId == cityId, cancellationToken);
        if (streetId.HasValue && street is null) return null;

        var languages = await db.Languages.OrderBy(l => l.LanguageId).Select(l => l.LanguageId).ToArrayAsync(cancellationToken);
        return new StreetDraft
        {
            Id = street?.Id ?? Guid.Empty,
            CityId = city.Id,
            CityName = DisplayName(city, langService.CurrentLanguageId),
            StreetTypeId = street?.StreetTypeId,
            PrimaryLanguageId = street?.PrimaryLanguageId ?? AppOptions.DefaultLanguage,
            Version = street?.Xmin ?? 0,
            Names = languages.Select(id => new AddressNameDraft(id,
                street?.Names.FirstOrDefault(n => n.LanguageId == id)?.Name ?? string.Empty)).ToArray(),
            NewTypeNames = languages.Select(id => new AddressNameDraft(id)).ToArray()
        };
    }

    public async Task<IReadOnlyList<ListItem<Guid>>> GetStreetTypesAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var language = langService.CurrentLanguageId;
        var types = await StreetTypes(db).AsNoTracking().Include(t => t.Names).ToListAsync(cancellationToken);
        return types.Select(t => new ListItem<Guid> { Id = t.Id, String = DisplayName(t, language) })
            .OrderBy(t => t.String).ThenBy(t => t.Id).ToArray();
    }

    public async Task<Guid> SaveStreetAsync(StreetDraft draft, CancellationToken cancellationToken = default)
    {
        await RequireStreetEditorAsync();
        var user = await authUser.GetUserAsync() ?? throw new InvalidOperationException(AdminResources.UserProfileRequired);
        var names = NormalizeNames(draft.Names);
        if (!names.TryGetValue(draft.PrimaryLanguageId, out var primary) || primary.Length == 0)
            throw new InvalidOperationException(DirectoryResources.StreetMainNameRequired);

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        // Параллельные сохранения в одном городе должны проверять дубли последовательно.
        await LockStreetCityAsync(db, draft.CityId, cancellationToken);
        var street = draft.Id == Guid.Empty
            ? new Street { CityId = draft.CityId, AuthorId = user.UserId }
            : await db.Streets.Include(s => s.Names)
                .SingleOrDefaultAsync(s => s.Id == draft.Id && s.CityId == draft.CityId, cancellationToken)
                ?? throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        if (draft.Id != Guid.Empty && street.Xmin != draft.Version)
            throw new DbUpdateConcurrencyException();

        var type = await FindStreetTypeAsync(db, draft, user.UserId, cancellationToken);
        if (!street.IsDeleted)
            await CheckStreetDuplicateAsync(db, street.Id, draft.CityId, type?.Id, names, cancellationToken);

        street.PrimaryLanguageId = draft.PrimaryLanguageId;
        street.StreetType = type;
        street.StreetTypeId = type?.Id;
        street.OwnerId = user.UserId;
        street.ModifyTime = DateTime.UtcNow;
        ApplyNames(street, names);
        if (draft.Id == Guid.Empty)
            db.Streets.Add(street);

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return street.Id;
    }

    public async Task SetStreetDeletedAsync(Guid id, bool deleted, CancellationToken cancellationToken = default)
    {
        await RequireStreetEditorAsync();
        var user = await authUser.GetUserAsync() ?? throw new InvalidOperationException(AdminResources.UserProfileRequired);
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var cityId = await db.Streets.Where(s => s.Id == id).Select(s => (Guid?)s.CityId).SingleOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        await LockStreetCityAsync(db, cityId, cancellationToken);
        var street = await db.Streets.Include(s => s.Names).SingleAsync(s => s.Id == id, cancellationToken);
        if (street.IsDeleted == deleted) return;
        if (!deleted)
            await CheckStreetDuplicateAsync(db, id, cityId, street.StreetTypeId,
                street.Names.ToDictionary(n => n.LanguageId, n => n.Name.Trim()), cancellationToken);

        // Фактические адреса продолжают ссылаться на эту улицу после удаления из списка.
        street.IsDeleted = deleted;
        street.OwnerId = user.UserId;
        street.ModifyTime = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private static async Task LockStreetCityAsync(AlbDbContext db, Guid cityId, CancellationToken cancellationToken)
    {
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT \"Id\" FROM \"Cities\" WHERE \"Id\" = {cityId} FOR UPDATE", cancellationToken);
        if (!await db.Cities.AnyAsync(c => c.Id == cityId && !c.IsDeleted, cancellationToken))
            throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
    }

    private static IQueryable<AddressObject> StreetTypes(AlbDbContext db) =>
        db.AddressObjects.Where(t => t.ObjectType == AddressObjectType.StreetType && !t.IsDeleted);

    private static async Task<AddressObject?> FindStreetTypeAsync(AlbDbContext db, StreetDraft draft, Guid ownerId,
        CancellationToken cancellationToken)
    {
        if (!draft.CreateStreetType)
            return draft.StreetTypeId is null ? null : await StreetTypes(db)
                .SingleOrDefaultAsync(t => t.Id == draft.StreetTypeId, cancellationToken)
                ?? throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);

        var names = NormalizeNames(draft.NewTypeNames).Where(n => n.Value.Length > 0).ToDictionary(n => n.Key, n => n.Value);
        if (names.Count == 0)
            throw new InvalidOperationException(DirectoryResources.StreetTypeNameRequired);

        await db.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT pg_advisory_xact_lock(hashtext({StreetTypeLock}))", cancellationToken);
        var types = await StreetTypes(db).Include(t => t.Names).ToListAsync(cancellationToken);
        var existing = types.FirstOrDefault(t => t.Names.Count(n => !string.IsNullOrWhiteSpace(n.Name)) == names.Count
            && t.Names.Where(n => !string.IsNullOrWhiteSpace(n.Name)).All(n =>
                names.TryGetValue(n.LanguageId, out var value) && string.Equals(n.Name.Trim(), value, StringComparison.OrdinalIgnoreCase)));
        if (existing is not null) return existing;

        var type = new AddressObject(AddressObjectType.StreetType)
        {
            Id = Guid.NewGuid(),
            AuthorId = ownerId,
            OwnerId = ownerId,
            PrimaryLanguageId = names.ContainsKey(draft.PrimaryLanguageId) ? draft.PrimaryLanguageId : names.Keys.First()
        };
        ApplyNames(type, names);
        db.AddressObjects.Add(type);
        return type;
    }

    private static async Task CheckStreetDuplicateAsync(AlbDbContext db, Guid id, Guid cityId, Guid? typeId,
        IReadOnlyDictionary<LanguageId, string> names, CancellationToken cancellationToken)
    {
        var all = await db.Streets.AsNoTracking()
            .Where(s => s.CityId == cityId && s.Id != id && s.StreetTypeId == typeId && !s.IsDeleted)
            .SelectMany(s => s.Names).Where(n => n.Name.Trim() != string.Empty).ToListAsync(cancellationToken);
        if (all.Any(n => names.TryGetValue(n.LanguageId, out var value) &&
            string.Equals(n.Name.Trim(), value, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException(DirectoryResources.DuplicateStreet);
    }

    private static Dictionary<LanguageId, string> NormalizeNames(IReadOnlyList<AddressNameDraft> names)
    {
        var result = names.ToDictionary(n => n.LanguageId, n => n.Name.Trim());
        if (result.Values.Any(name => name.Length > AddressObjectName.NameMaxLength))
            throw new InvalidOperationException(string.Format(DirectoryResources.NameTooLong, AddressObjectName.NameMaxLength));
        return result;
    }

    private static void ApplyNames(AddressObject obj, IReadOnlyDictionary<LanguageId, string> names)
    {
        foreach (var (language, value) in names)
        {
            var name = obj.Names.FirstOrDefault(n => n.LanguageId == language);
            if (name is not null)
                name.Name = value;
            else if (value.Length > 0)
                obj.Names.Add(new AddressObjectName { Id = Guid.NewGuid(), LanguageId = language, Name = value });
        }
    }

    private static string DisplayName(AddressObject obj, LanguageId language) =>
        obj.Names.Where(n => !string.IsNullOrWhiteSpace(n.Name))
            .OrderBy(n => n.LanguageId == language ? 0 : n.LanguageId == obj.PrimaryLanguageId ? 1 : 2)
            .ThenBy(n => n.LanguageId).FirstOrDefault()?.Name ?? string.Empty;
}
