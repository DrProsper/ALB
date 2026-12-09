using ALB.AppModel.Models.ClientModels;
using ALB.AppModel.Services.Common;
using ALB.AppModel.Services.Users;
using ALB.CommonLibrary;
using ALB.CommonLibrary.Extensions;
using ALB.DataModel;
using ALB.DataModel.ClientModels;
using ALB.DataModel.Data;
using ALB.DataModel.Localization;
using ALB.IdentityModel.Data;
using ALB.IdentityModel.Services;
using ALB.Resources;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Security.Claims;

namespace ALB.AppModel.Services.Clients;

public sealed partial class ClientDirectoryService(
    IDbContextFactory<AlbDbContext> contextFactory, IDbContextFactory<MyIdentityDbContext> identityFactory,
    IAuthUser authUser, AuthenticationStateProvider authentication, IConfiguration? configuration = null,
    ILogger<ClientDirectoryService>? logger = null)
{
    private const string NonDigits = "[^0-9]";
    private const string ReplaceAll = "g";
    private const string RuEmailPattern = "%.ru%";
    private const int ExcludedLegacyRegion = 1;
    private const int DefaultDocumentUploadLimit = 32 * 1024 * 1024;
    private const string DocumentUploadSetting = "ClientDirectory:MaxDocumentBytes";
    private const double SlowContactSearchThresholdMs = 250;
    private const string SlowContactSearchLog = "Contact search took {TotalMs:F1} ms (context and open {OpenMs:F1} ms, count {CountMs:F1} ms, rows {RowsMs:F1} ms, count reused {CountReused}).";
    public int DocumentUploadLimit { get; } = int.TryParse(configuration?[DocumentUploadSetting], out var bytes) && bytes > 0
        ? bytes : DefaultDocumentUploadLimit;

    public async Task<ClaimsPrincipal> GetPrincipalAsync() => (await authentication.GetAuthenticationStateAsync()).User;

    private async Task<Guid> RequireActorAsync(string right)
    {
        if (!DirectoryRights.Allows(await GetPrincipalAsync(), right))
            throw new InvalidOperationException(DirectoryResources.DirectoryAccessDenied);
        return (await authUser.GetUserAsync())?.UserId
            ?? throw new InvalidOperationException(AdminResources.UserProfileRequired);
    }

    public async Task<ListData<ClientRow>> SearchClientsAsync(ClientFilter filter, ListOptions options,
        CancellationToken cancellationToken = default, int? knownTotal = null)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var matches = ClientQuery(db, filter);
        var total = knownTotal ?? await matches.CountAsync(cancellationToken);
        var data = ClientRows(matches, filter.Language);
        var rows = await data.OrderBy(c => c.Name).ThenBy(c => c.Id).GetPage(options).ToListAsync(cancellationToken);
        return new ListData<ClientRow> { Items = rows, TotalItems = total };
    }

    public async Task<LookupOption?> GetOrganizationChoiceAsync(Guid clientId, LanguageId language)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await ClientRows(db.Clients.AsNoTracking().Where(client => client.Id == clientId), language)
            .Select(client => new LookupOption(client.Id, client.Name, null, null)).SingleOrDefaultAsync();
    }

    public async Task<ListData<ContactRow>> SearchContactsAsync(ContactFilter filter, ListOptions options,
        CancellationToken cancellationToken = default, int? knownTotal = null)
    {
        var started = Stopwatch.GetTimestamp();
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        // Подсчёт и чтение диапазона используют одно подключение. Его открытие замеряется отдельно.
        await db.Database.OpenConnectionAsync(cancellationToken);
        var opened = Stopwatch.GetTimestamp();
        var matches = ContactQuery(db, filter);
        var total = knownTotal ?? await matches.CountAsync(cancellationToken);
        var counted = Stopwatch.GetTimestamp();

        // Картотека всегда сортируется по русскому ФИО. Уникальный перевод на этот язык даёт ключ сортировки одним соединением.
        var russianNames = db.ContactTranslations.Where(name => name.LanguageId == LanguageId.Russian);
        var sorted = from contact in matches
                     join name in russianNames on contact.Id equals name.ContactId into names
                     from name in names.DefaultIfEmpty()
                     let sortName = name == null ? null : (name.LastName ?? string.Empty) + " " +
                         (name.MiddleName ?? string.Empty) + " " + (name.FirstName ?? string.Empty)
                     orderby sortName, contact.Id
                     select contact;

        // Виртуальному списку нужны переводы и признаки только для выбранного диапазона.
        var page = options.SortColumn is null
            ? ContactRows(sorted.GetPage(options), filter.Language)
            : ContactRows(sorted, filter.Language).GetPage(options);
        var rows = await page.ToListAsync(cancellationToken);

        var finished = Stopwatch.GetTimestamp();
        var elapsed = Stopwatch.GetElapsedTime(started, finished).TotalMilliseconds;
        if (elapsed >= SlowContactSearchThresholdMs)
            logger?.LogDebug(SlowContactSearchLog, elapsed, Stopwatch.GetElapsedTime(started, opened).TotalMilliseconds,
                Stopwatch.GetElapsedTime(opened, counted).TotalMilliseconds, Stopwatch.GetElapsedTime(counted, finished).TotalMilliseconds,
                knownTotal.HasValue);
        return new ListData<ContactRow> { Items = rows, TotalItems = total };
    }

    public async Task<Guid[]> GetMatchingContactIdsAsync(ContactFilter filter)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await ContactQuery(db, filter with { ShowDeleted = false }).Select(c => c.Id).ToArrayAsync();
    }

    public async Task<IReadOnlyList<LookupOption>> GetLookupsAsync(DirectoryLookupKind kind, LanguageId language,
        CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var rows = await db.DirectoryLookups.AsNoTracking().Where(x => x.Kind == kind && !x.IsRetired)
            .Select(x => new LookupOption(x.Id,
                language == LanguageId.English && x.NameEnglish != null && x.NameEnglish != string.Empty ? x.NameEnglish :
                language == LanguageId.Ukrain && x.NameUkrainian != null && x.NameUkrainian != string.Empty ? x.NameUkrainian : x.Name,
                x.Category, x.Subcategory)).ToListAsync(cancellationToken);
        return rows.OrderBy(x => x.Name).ToArray();
    }

    public async Task<IReadOnlyList<LookupOption>> FindOrganizationsAsync(string? search, Guid? excludedId,
        LanguageId language, CancellationToken cancellationToken)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await ClientRows(ClientQuery(db, new ClientFilter { Name = search }), language)
            .Where(x => x.Id != excludedId).OrderBy(x => x.Name).ThenBy(x => x.Id).Take(40)
            .Select(x => new LookupOption(x.Id, x.Name, null, null)).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetDepartmentsAsync(Guid clientId, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await db.Contacts.AsNoTracking().Where(x => x.ClientId == clientId && !x.IsDeleted &&
                x.Department != null && x.Department != string.Empty)
            .Select(x => x.Department!).Distinct().OrderBy(x => x).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetSalutationsAsync(LanguageId language, string? search, CancellationToken cancellationToken)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var query = db.ContactTranslations.AsNoTracking().Where(x => x.LanguageId == language &&
            x.Salutation != null && x.Salutation != string.Empty);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = DirectorySearch.ContainsPattern(search);
            query = query.Where(x => EF.Functions.ILike(x.Salutation!, pattern, @"\"));
        }
        return await query.Select(x => x.Salutation!).Distinct().OrderBy(x => x).Take(30).ToListAsync(cancellationToken);
    }

    private static IQueryable<Client> ClientQuery(AlbDbContext db, ClientFilter filter)
    {
        var query = db.Clients.AsNoTracking().Where(c => filter.ShowDeleted || !c.IsDeleted);
        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            var pattern = DirectorySearch.ContainsPattern(filter.Name);
            query = query.Where(c => c.Translations.Any(t => EF.Functions.ILike(t.Name!, pattern, @"\") ||
                EF.Functions.ILike(t.ExtendedName!, pattern, @"\")));
        }
        if (!string.IsNullOrWhiteSpace(filter.Address))
        {
            var pattern = DirectorySearch.ContainsPattern(filter.Address);
            query = query.Where(c => c.Address != null && c.Address.Texts.Any(t => EF.Functions.ILike(t.Text, pattern, @"\")));
        }
        if (!string.IsNullOrWhiteSpace(filter.Postcode))
        {
            var postcode = filter.Postcode.Trim();
            query = query.Where(c => c.Address != null && c.Address.ZipCode == postcode);
        }
        var phone = DirectorySearch.Digits(filter.Phone);
        if (phone.Length > 0)
            query = query.Where(c => AlbDbContext.ReplacePattern(c.Phone ?? string.Empty, NonDigits, string.Empty, ReplaceAll).Contains(phone) ||
                AlbDbContext.ReplacePattern(c.AlternatePhone ?? string.Empty, NonDigits, string.Empty, ReplaceAll).Contains(phone));
        var fax = DirectorySearch.Digits(filter.Fax);
        if (fax.Length > 0)
            query = query.Where(c => AlbDbContext.ReplacePattern(c.Fax ?? string.Empty, NonDigits, string.Empty, ReplaceAll).Contains(fax) ||
                AlbDbContext.ReplacePattern(c.AlternateFax ?? string.Empty, NonDigits, string.Empty, ReplaceAll).Contains(fax));
        if (!string.IsNullOrWhiteSpace(filter.Vat))
        {
            var pattern = DirectorySearch.ContainsPattern(filter.Vat);
            query = query.Where(c => EF.Functions.ILike(c.VatNumber!, pattern, @"\"));
        }
        if (!string.IsNullOrWhiteSpace(filter.Tax))
        {
            var pattern = DirectorySearch.ContainsPattern(filter.Tax);
            query = query.Where(c => EF.Functions.ILike(c.TaxNumber!, pattern, @"\"));
        }
        if (filter.ProfileId.HasValue)
            query = query.Where(c => c.ProfileId == filter.ProfileId);
        if (filter.MinistryId.HasValue)
            query = query.Where(c => c.MinistryId == filter.MinistryId);
        if (filter.EquipmentCategory != null || filter.EquipmentSubcategory != null || filter.EquipmentId.HasValue)
            query = query.Where(c => db.ContactEquipment.Any(e =>
                c.Contacts.Any(p => !p.IsDeleted && p.Id == e.ContactId) &&
                (filter.EquipmentCategory == null || e.Equipment.Category == filter.EquipmentCategory) &&
                (filter.EquipmentSubcategory == null || e.Equipment.Subcategory == filter.EquipmentSubcategory) &&
                (!filter.EquipmentId.HasValue || e.EquipmentId == filter.EquipmentId)));
        if (!string.IsNullOrWhiteSpace(filter.ResultFilter))
        {
            var pattern = DirectorySearch.ContainsPattern(filter.ResultFilter);
            query = query.Where(c => EF.Functions.ILike(c.Code!, pattern, @"\") ||
                c.Translations.Any(t => EF.Functions.ILike(t.Name!, pattern, @"\")) ||
                c.Address != null && c.Address.Texts.Any(t => EF.Functions.ILike(t.Text, pattern, @"\")));
        }
        return query;
    }

    private static IQueryable<Contact> ContactQuery(AlbDbContext db, ContactFilter filter)
    {
        var query = db.Contacts.AsNoTracking().Where(c => filter.ShowDeleted || !c.IsDeleted && !c.Client.IsDeleted);
        if (filter.ClientId.HasValue)
            query = query.Where(c => c.ClientId == filter.ClientId);
        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            var russian = filter.Language == LanguageId.Russian;
            var text = russian ? filter.Name.Replace('ё', 'е').Replace('Ё', 'Е') : filter.Name;
            var pattern = DirectorySearch.ContainsPattern(text);
            query = query.Where(c => c.Translations.Any(t => t.LanguageId == filter.Language &&
                (EF.Functions.ILike(t.FirstName!, pattern, @"\") || EF.Functions.ILike(t.MiddleName!, pattern, @"\") ||
                 EF.Functions.ILike(russian ? t.LastName!.Replace("ё", "е").Replace("Ё", "Е") : t.LastName!, pattern, @"\"))));
        }
        if (!string.IsNullOrWhiteSpace(filter.JobTitle))
        {
            var pattern = DirectorySearch.ContainsPattern(filter.JobTitle);
            query = query.Where(c => c.Translations.Any(t => t.LanguageId == filter.Language && EF.Functions.ILike(t.JobTitle!, pattern, @"\")));
        }
        var phone = DirectorySearch.Digits(filter.Phone);
        if (phone.Length > 0)
            query = query.Where(c => AlbDbContext.ReplacePattern(c.Phone ?? string.Empty, NonDigits, string.Empty, ReplaceAll).Contains(phone) ||
                AlbDbContext.ReplacePattern(c.AlternatePhone ?? string.Empty, NonDigits, string.Empty, ReplaceAll).Contains(phone) ||
                AlbDbContext.ReplacePattern(c.MobilePhone ?? string.Empty, NonDigits, string.Empty, ReplaceAll).Contains(phone) ||
                AlbDbContext.ReplacePattern(c.AlternateMobilePhone ?? string.Empty, NonDigits, string.Empty, ReplaceAll).Contains(phone));
        if (!string.IsNullOrWhiteSpace(filter.Department))
            query = query.Where(c => c.Department == filter.Department);
        if (filter.OnlyWithEmail)
            query = query.Where(c => c.Email != null && c.Email.Trim() != string.Empty);
        if (filter.ProfileId.HasValue)
            query = query.Where(c => c.Client.ProfileId == filter.ProfileId);
        if (filter.CreatedAfter is { } date)
        {
            var timestamp = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            // Старая форма отбирала только контакты с операцией Add. Дата карточки могла отличаться.
            query = query.Where(c => (c.ContactIdOld == null ? c.CreateTime : c.LegacyAddedAt) > timestamp);
        }
        return query;
    }

    internal static IQueryable<ClientRow> ClientRows(IQueryable<Client> query, LanguageId language) =>
        query.Select(c => new ClientRow
        {
            Id = c.Id,
            ParentId = c.ParentId,
            Name = c.Translations.Where(t => t.Name != null && t.Name.Trim() != string.Empty)
                .OrderBy(t => t.LanguageId == language ? 0 : t.LanguageId == c.PreferredLanguageId ? 1 : 2)
                .ThenBy(t => t.LanguageId).Select(t => t.Name).FirstOrDefault() ?? string.Empty,
            Address = c.Address == null ? string.Empty : c.Address.Texts
                .OrderBy(t => t.LanguageId == language ? 0 : t.LanguageId == c.Address.PrimaryLanguageId ? 1 : 2)
                .ThenBy(t => t.LanguageId).Select(t => t.Text).FirstOrDefault() ?? string.Empty,
            Phone = c.Phone,
            Fax = c.Fax,
            Code = c.Code,
            IsDeleted = c.IsDeleted,
            IsBlacklisted = c.IsBlacklisted,
            IsSanctionsChecked = c.IsSanctionsChecked
        });

    internal static IQueryable<ContactRow> ContactRows(IQueryable<Contact> query, LanguageId language) =>
        from c in query
        // Выбираем нужный перевод один раз для всех колонок, включая ФИО и должность.
        from name in c.Translations.OrderBy(t => t.LanguageId == language ? 0 : t.LanguageId == c.PreferredLanguageId ? 1 : 2)
            .ThenBy(t => t.LanguageId).Take(1).DefaultIfEmpty()
        select new ContactRow
        {
            Id = c.Id,
            ClientId = c.ClientId,
            Name = name == null ? string.Empty : ((name.LastName ?? string.Empty) + " " +
                (name.FirstName ?? string.Empty) + " " + (name.MiddleName ?? string.Empty)).Trim(),
            ClientName = c.Client.Translations.Where(t => t.Name != null && t.Name.Trim() != string.Empty)
                .OrderBy(t => t.LanguageId == language ? 0 : t.LanguageId == c.Client.PreferredLanguageId ? 1 : 2)
                .ThenBy(t => t.LanguageId).Select(t => t.Name).FirstOrDefault() ?? string.Empty,
            Address = c.Client.Address == null ? string.Empty : c.Client.Address.Texts
                .OrderBy(t => t.LanguageId == language ? 0 : t.LanguageId == c.Client.Address.PrimaryLanguageId ? 1 : 2)
                .ThenBy(t => t.LanguageId).Select(t => t.Text).FirstOrDefault() ?? string.Empty,
            Salutation = name == null ? null : name.Salutation,
            FirstName = name == null ? null : name.FirstName,
            MiddleName = name == null ? null : name.MiddleName,
            LastName = name == null ? null : name.LastName,
            JobTitle = name == null ? null : name.JobTitle,
            Department = c.Department,
            Phone = c.Phone,
            AlternatePhone = c.AlternatePhone,
            MobilePhone = c.MobilePhone,
            Email = c.Email,
            Fax = c.Fax,
            ClientFax = c.Client.Fax,
            IsBlacklisted = c.IsBlacklisted,
            IsExported = c.IsExported,
            HasEquipment = c.HasInstalledEquipment || c.Equipment.Any(),
            HasEvents = c.Events.Any(e => !e.Event.IsDeleted),
            IsDeleted = c.IsDeleted || c.Client.IsDeleted
        };
}
