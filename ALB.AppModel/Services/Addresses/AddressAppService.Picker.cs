using ALB.AppModel.Models.AddressModels;
using ALB.AppModel.Services.Clients;
using ALB.AppModel.Services.Common;
using ALB.DataModel.AddressModels;
using ALB.DataModel.Data;
using ALB.DataModel.Localization;
using ALB.Resources;
using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Services.Addresses;

internal partial class AddressAppService
{
    private const int ChoiceLimit = 50;

    public async Task<IReadOnlyList<AddressChoice>> FindAddressChoicesAsync(AddressObjectType kind, string? search,
        Guid? countryId, Guid? regionId, Guid? cityId, string? postcode, CancellationToken cancellationToken)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var query = AddressChoices(db, kind, search, null, countryId, regionId, cityId, postcode);
        return await query.OrderBy(x => x.Name).ThenBy(x => x.Id).Take(ChoiceLimit).ToListAsync(cancellationToken);
    }

    public async Task<AddressChoice?> GetAddressChoiceAsync(AddressObjectType kind, Guid? id, CancellationToken cancellationToken = default)
    {
        if (id is null) return null;
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await AddressChoices(db, kind, null, id, null, null, null, null).SingleOrDefaultAsync(cancellationToken);
    }

    private IQueryable<AddressChoice> AddressChoices(AlbDbContext db, AddressObjectType kind, string? search,
        Guid? exactId, Guid? countryId, Guid? regionId, Guid? cityId, string? postcode)
    {
        var language = langService.CurrentLanguageId;
        return kind switch
        {
            AddressObjectType.Country => Match(db.Countries.AsNoTracking(), exactId, search).Select(c => new AddressChoice
            {
                Id = c.Id, CountryId = c.Id, PhoneCode = c.PhoneCode,
                Name = c.Names.Where(n => n.Name.Trim() != string.Empty)
                    .OrderBy(n => n.LanguageId == language ? 0 : n.LanguageId == c.PrimaryLanguageId ? 1 : 2)
                    .ThenBy(n => n.LanguageId).Select(n => n.Name).FirstOrDefault() ?? string.Empty
            }),
            AddressObjectType.Region => Match(db.Regions.AsNoTracking().Where(r => countryId == null || r.CountryId == countryId), exactId, search)
                .Select(r => new AddressChoice
                {
                    Id = r.Id, CountryId = r.CountryId, RegionId = r.Id,
                    Name = r.Names.Where(n => n.Name.Trim() != string.Empty)
                        .OrderBy(n => n.LanguageId == language ? 0 : n.LanguageId == r.PrimaryLanguageId ? 1 : 2)
                        .ThenBy(n => n.LanguageId).Select(n => n.Name).FirstOrDefault() ?? string.Empty
                }),
            AddressObjectType.City => Match(db.Cities.AsNoTracking().Where(c => (countryId == null || c.CountryId == countryId) &&
                (regionId == null || c.RegionId == regionId) && (postcode == null || c.Zipcode == postcode)), exactId, search)
                .Select(c => new AddressChoice
                {
                    Id = c.Id, CityId = c.Id, CountryId = c.CountryId, RegionId = c.RegionId,
                    PhoneCode = c.PhoneCode, Postcode = c.Zipcode,
                    Name = c.Names.Where(n => n.Name.Trim() != string.Empty)
                        .OrderBy(n => n.LanguageId == language ? 0 : n.LanguageId == c.PrimaryLanguageId ? 1 : 2)
                        .ThenBy(n => n.LanguageId).Select(n => n.Name).FirstOrDefault() ?? string.Empty
                }),
            AddressObjectType.Street => Match(db.Streets.AsNoTracking().Where(s => (cityId == null || s.CityId == cityId) &&
                (regionId == null || s.City.RegionId == regionId) && (countryId == null || s.City.CountryId == countryId)), exactId, search)
                .Select(s => new AddressChoice
                {
                    Id = s.Id, CityId = s.CityId, CountryId = s.City.CountryId, RegionId = s.City.RegionId,
                    Name = s.Names.Where(n => n.Name.Trim() != string.Empty)
                        .OrderBy(n => n.LanguageId == language ? 0 : n.LanguageId == s.PrimaryLanguageId ? 1 : 2)
                        .ThenBy(n => n.LanguageId).Select(n => n.Name).FirstOrDefault() ?? string.Empty
                }),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
    }

    private static IQueryable<T> Match<T>(IQueryable<T> query, Guid? exactId, string? search) where T : AddressObject
    {
        // Прямое чтение показывает и удалённую строку, если на неё ссылается прежняя карточка.
        if (exactId is not null) return query.Where(x => x.Id == exactId);
        query = query.Where(x => !x.IsDeleted);
        if (string.IsNullOrWhiteSpace(search)) return query;
        var pattern = DirectorySearch.ContainsPattern(search);
        return query.Where(x => x.Names.Any(n => EF.Functions.ILike(n.Name, pattern, @"\")));
    }

    internal static async Task ValidateAddressAsync(AlbDbContext db, Address address)
    {
        var region = address.RegionId is { } regionId
            ? await db.Regions.AsNoTracking().Where(r => r.Id == regionId).Select(r => new { r.CountryId }).SingleOrDefaultAsync()
            : null;
        var city = address.CityId is { } cityId
            ? await db.Cities.AsNoTracking().Where(c => c.Id == cityId).Select(c => new { c.CountryId, c.RegionId }).SingleOrDefaultAsync()
            : null;
        var streetCityId = address.StreetId is { } streetId
            ? await db.Streets.AsNoTracking().Where(s => s.Id == streetId).Select(s => (Guid?)s.CityId).SingleOrDefaultAsync()
            : null;

        if (address.CountryId is { } countryId && !await db.Countries.AnyAsync(c => c.Id == countryId) ||
            address.RegionId is not null && (region is null || address.CountryId is not null && region.CountryId != address.CountryId) ||
            address.CityId is not null && (city is null || address.RegionId is not null && city.RegionId != address.RegionId ||
                address.CountryId is not null && city.CountryId != address.CountryId) ||
            address.StreetId is not null && (streetCityId is null || streetCityId != address.CityId))
            throw new InvalidOperationException(DirectoryResources.AddressLinkConflict);
    }

    public async Task<IReadOnlyList<AddressText>> BuildAddressTextsAsync(Address address)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        await ValidateAddressAsync(db, address);
        var cityType = await db.Cities.AsNoTracking().Where(c => c.Id == address.CityId)
            .Select(c => (Guid?)c.CityTypeId).SingleOrDefaultAsync();
        var streetType = await db.Streets.AsNoTracking().Where(s => s.Id == address.StreetId)
            .Select(s => s.StreetTypeId).SingleOrDefaultAsync();
        var ids = new[] { address.CountryId, address.RegionId, address.CityId, address.StreetId, cityType, streetType }
            .Where(i => i.HasValue).Select(i => i!.Value).Distinct().ToArray();
        var names = await db.AddressObjectNames.AsNoTracking().Where(n => ids.Contains(n.AddressObjectId))
            .ToListAsync();

        return ClientDirectoryService.CardLanguages.Select(language =>
        {
            string Name(Guid? id, string label, bool optionalType = false)
            {
                if (id is null || optionalType && !names.Any(n => n.AddressObjectId == id && !string.IsNullOrWhiteSpace(n.Name)))
                    return string.Empty;
                var text = names.FirstOrDefault(n => n.AddressObjectId == id && n.LanguageId == language)?.Name;
                return !string.IsNullOrWhiteSpace(text) ? text.Trim() :
                    throw new InvalidOperationException(string.Format(DirectoryResources.AddressMissingTranslation,
                        string.Join(" / ", label, Languages.Name(language))));
            }

            var english = language == LanguageId.English;
            string WithType(string name, string type) => english ? JoinAddress(" ", name, type) : JoinAddress(" ", type, name);
            var country = Name(address.CountryId, AddressResources.Country);
            var region = Name(address.RegionId, AddressResources.Region);
            var city = WithType(Name(address.CityId, AddressResources.City), Name(cityType, AddressResources.CityType, true));
            var street = WithType(Name(address.StreetId, DirectoryResources.Street), Name(streetType, DirectoryResources.StreetType, true));
            // В английском варианте дом идёт перед улицей, а индекс после страны.
            var text = english
                ? JoinAddress(", ", address.House, street, city, region, country, address.ZipCode, address.AddInfo)
                : JoinAddress(", ", street, address.House, city, region, address.ZipCode, country, address.AddInfo);
            return new AddressText { LanguageId = language, Text = text };
        }).ToArray();
    }

    private static string JoinAddress(string separator, params string[] pieces) =>
        string.Join(separator, pieces.Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p.Trim()));
}
