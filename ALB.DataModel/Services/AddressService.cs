using ALB.CommonLibrary;
using ALB.CommonLibrary.Extensions;

namespace ALB.DataModel.Services;

public class AddressService(IDbContextFactory<AlbDbContext> dbContextFactory, ILangService langService)
    : IAddressService
{
    private AlbDbContext DbContext { get; set; } = dbContextFactory.CreateDbContext();

    /// <summary>
    /// Признак для отображения удаленных записей.
    /// Для отображения нужно вызывать .WithDeleted().List...
    /// </summary>
    private bool IncludeDeleted { get; set; }
    private Country? CurrentCountry { get; set; }
    private Region? CurrentRegion { get; set; }
    private City? CurrentCity { get; set; }

    public IAddressService WithDeleted()
    {
        IncludeDeleted = true;
        return this;
    }

    #region Country
    /// <summary>
    /// Возвращает список стран в виде <see cref="ListItem{TValue}"/>,
    /// где <typeparam name="string">TValue</typeparam>
    /// </summary>
    /// <param name="searchName">Строка поиска наименования</param>

    public async Task<IEnumerable<ListItem<Guid>>> CountryListItemsAsync(string searchName = "")
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        var countries = db.Countries.AsNoTracking().Where(x => !x.IsDeleted || IncludeDeleted);
        return await WithDisplayNames(countries, langService.CurrentLanguageId)
            .Where(item => EF.Functions.ILike(item.String, searchName.ToIlike()))
            .OrderBy(item => item.String)
            .ToListAsync();
    }

    public async Task<int> DeleteCountryAsync(Guid id, bool forceDelete = false)
    {
        var c = await DbContext.Countries.FirstOrDefaultAsync(x => x.Id == id);
        if (c is null) return 0;
        if (forceDelete)
        {
            DbContext.Countries.Remove(c);
        }
        else
        {
            c.IsDeleted = true;
        }
        await DbContext.SaveChangesAsync();
        return 1;
    }

    public Country? Country(Guid id, bool withNames = false) => Country(DbContext, id, withNames);

    public Country? Country(AlbDbContext db, Guid id, bool withNames = false)
    {
        CurrentCountry = id == Guid.Empty ? null
            : GetCountryQuery(db, id, withNames).FirstOrDefault();
        return CurrentCountry;
    }

    public async Task<Country?> CountryAsync(Guid id, bool withNames = false) =>
        await CountryAsync(DbContext, id, withNames);

    public async Task<Country?> CountryAsync(AlbDbContext db, Guid id, bool withNames = false)
    {
        CurrentCountry = id == Guid.Empty ? null
            : await GetCountryQuery(db, id, withNames).FirstOrDefaultAsync();
        return CurrentCountry;
    }

    public string CountryName(Guid id, Language language)
    {
        using var db = dbContextFactory.CreateDbContext();
        return CountryNameQuery(db, id, language).FirstOrDefault() ?? string.Empty;
    }

    public async Task<string> CountryNameAsync(Guid id, Language language)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        return await CountryNameQuery(db, id, language).FirstOrDefaultAsync() ?? string.Empty;
    }

    private IQueryable<string> CountryNameQuery(AlbDbContext db, Guid id, Language language)
    {
        var countries = db.Countries.AsNoTracking().Where(country => country.Id == id);
        // Основное имя подставляем при просмотре. При явном выборе языка требуется его перевод.
        var languageId = language?.LanguageId ?? LanguageId.None;
        if (languageId == LanguageId.None)
            return WithDisplayNames(countries, langService.CurrentLanguageId).Select(item => item.String);

        return countries.SelectMany(country => country.Names)
            .Where(name => name.LanguageId == languageId && name.Name.Trim() != "")
            .Select(name => name.Name);
    }


    private IQueryable<Country> GetCountryQuery(AlbDbContext db, Guid id, bool withNames)
    {
        IQueryable<Country> c;
        if (withNames)
        {
            c = db.Countries.Where(c => c.Id == id).Include(x => x.Names);
            c.Load();
        }
        else
        {
            c = db.Countries.Where(c => c.Id == id);
        }
        return c;
    }
    #endregion Country

    #region Region
    public async Task<IEnumerable<ListItem<Guid>>> RegionListAsync(Guid Id, ListOptions options)
    {
        if (Id == Guid.Empty) return [];

        //options.SortColumn ??= "String";
        var regions = await RegionListQuery(Id, options)
            .GetPage(options)
            .AsNoTracking()
            .ToListAsync();
        return regions;
    }

    public async Task<int> RegionListCountAsync(Guid Id, ListOptions options)
    {
        if (Id == Guid.Empty) return 0;
        return await RegionListQuery(Id, options).CountAsync();
    }

    public async Task<int> DeleteRegionAsync(Guid id, bool forceDelete = false)
    {
        var r = await DbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
        if (r is null) return 0;

        if (forceDelete)
        {
            DbContext.Regions.Remove(r);
        }
        else
        {
            r.IsDeleted = true;
        }
        await DbContext.SaveChangesAsync();
        return 1;
    }

    private IQueryable<ListItem<Guid>> RegionListQuery(Guid countryId, ListOptions options)
    {
        var languageId = langService.CurrentLanguageId;

        DbContext = dbContextFactory.CreateDbContext();
        IQueryable<ListItem<Guid>> queryable;

        // при поиске региона не учитываем страну
        if (string.IsNullOrEmpty(options.SearchString))
        {
            queryable = from region in DbContext.Regions
                        from name in region.Names
                        where region.CountryId == countryId
                              && name.LanguageId == languageId
                              && (!region.IsDeleted || region.IsDeleted == IncludeDeleted)
                        orderby name.Name
                        select new ListItem<Guid>(region.Id, name.Name);
        }
        else
        {
            queryable = from region in DbContext.Regions
                        from name in region.Names
                        where name.LanguageId == languageId
                              && EF.Functions.ILike(name.Name, options.SearchString.ToIlike())
                              && (!region.IsDeleted || region.IsDeleted == IncludeDeleted)
                        orderby name.Name
                        select new ListItem<Guid>(region.Id, name.Name);
        }
        return queryable;
    }

    public Region? Region(Guid id, bool withNames = false) =>
        Region(DbContext, id, withNames);

    public Region? Region(AlbDbContext db, Guid id, bool withNames = false)
    {
        CurrentRegion = id == Guid.Empty ? null
            : GetRegionQuery(db, id, withNames).FirstOrDefault();
        return CurrentRegion;
    }

    public async Task<Region?> RegionAsync(Guid id, bool withNames = false) =>
        await RegionAsync(DbContext, id, withNames);

    public async Task<Region?> RegionAsync(AlbDbContext db, Guid id, bool withNames = false)
    {
        CurrentRegion = id == Guid.Empty ? null
            : await GetRegionQuery(db, id, withNames).FirstOrDefaultAsync();
        return CurrentRegion;
    }

    private IQueryable<Region> GetRegionQuery(AlbDbContext db, Guid id, bool withNames)
    {
        IQueryable<Region> c;
        if (withNames)
        {
            c = db.Regions.Where(c => c.Id == id).Include(x => x.Names);
            c.Load();
        }
        else
        {
            c = db.Regions.Where(c => c.Id == id);
        }
        return c;
    }
    #endregion Region

    #region City
    public City? City(Guid id, bool withNames = false) =>
        City(DbContext, id, withNames);

    public City? City(AlbDbContext db, Guid id, bool withNames = false)
    {
        CurrentCity = id == Guid.Empty ? null
            : GetCityQuery(db, id, withNames).FirstOrDefault();
        return CurrentCity;
    }

    public async Task<City?> CityAsync(Guid id, bool withNames = false) =>
        await CityAsync(DbContext, id, withNames);

    public async Task<City?> CityAsync(AlbDbContext db, Guid id, bool withNames = false)
    {
        CurrentCity = id == Guid.Empty ? null
            : await GetCityQuery(db, id, withNames).FirstOrDefaultAsync();
        return CurrentCity;
    }

    public async Task<IEnumerable<ListItem<Guid>>> CityListAsync(Guid countryId, Guid? regionId, ListOptions options)
    {
        if (countryId == Guid.Empty) return Enumerable.Empty<ListItem<Guid>>();

        await using var db = await dbContextFactory.CreateDbContextAsync();
        var cities = await CityListQuery(db, countryId, regionId, options)
            .GetPage(options)
            .ToListAsync();
        return cities;
    }

    public async Task<int> CityListCountAsync(Guid countryId, Guid? regionId, ListOptions options)
    {
        if (countryId == Guid.Empty) return 0;
        await using var db = await dbContextFactory.CreateDbContextAsync();
        return await CityListQuery(db, countryId, regionId, options).CountAsync();
    }

    private IQueryable<City> GetCityQuery(AlbDbContext db, Guid id, bool withNames)
    {
        IQueryable<City> c;
        if (withNames)
        {
            c = db.Cities.Where(c => c.Id == id).Include(x => x.Names);
            c.Load();
        }
        else
        {
            c = db.Cities.Where(c => c.Id == id);
        }
        return c;
    }

    private IQueryable<ListItem<Guid>> CityListQuery(AlbDbContext db, Guid countryId, Guid? regionId, ListOptions options)
    {
        var cities = db.Cities.AsNoTracking()
            .Where(city => city.CountryId == countryId && (!city.IsDeleted || IncludeDeleted));
        // Пустой выбор региона оставляет города всей страны, включая города без региона.
        if (string.IsNullOrEmpty(options.SearchString) && regionId.HasValue && regionId != Guid.Empty)
            cities = cities.Where(city => city.RegionId == regionId);

        var names = WithDisplayNames(cities, langService.CurrentLanguageId);
        if (!string.IsNullOrEmpty(options.SearchString))
            names = names.Where(item => EF.Functions.ILike(item.String, options.SearchString.ToIlike()));

        return names.OrderBy(item => item.String).ThenBy(item => item.Id);
    }

    private static IQueryable<ListItem<Guid>> WithDisplayNames(
        IQueryable<AddressObject> addresses, LanguageId languageId) =>
        addresses.Select(address => new ListItem<Guid>
        {
            Id = address.Id,
            String = address.Names.Where(name => name.Name.Trim() != "")
                .OrderBy(name => name.LanguageId == languageId ? 0 : name.LanguageId == address.PrimaryLanguageId ? 1 : 2)
                .ThenBy(name => name.LanguageId)
                .Select(name => name.Name)
                .FirstOrDefault() ?? string.Empty
        });

    public async Task<int> DeleteCityAsync(Guid id, bool forceDelete = false)
    {
        var r = await DbContext.Cities.FirstOrDefaultAsync(x => x.Id == id);
        if (r is null) return 0;

        if (forceDelete)
        {
            DbContext.Cities.Remove(r);
        }
        else
        {
            r.IsDeleted = true;
        }
        await DbContext.SaveChangesAsync();
        return 1;
    }

    public async Task<IEnumerable<ListItem<Guid>>> CityTypesList(Guid selectedTypeId = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        var types = await WithDisplayNames(db.AddressObjects.AsNoTracking()
                .Where(type => type.ObjectType == AddressObjectType.CityType && !type.IsDeleted), langService.CurrentLanguageId)
            .OrderBy(item => item.Id).ToListAsync();

        // Импортированные варианты могут иметь одинаковую подпись при разных переводах. При правке сохраняем выбранный GUID.
        return types.GroupBy(item => item.String.Trim(), StringComparer.CurrentCultureIgnoreCase)
            .Select(group => group.FirstOrDefault(item => item.Id == selectedTypeId) ?? group.First())
            .OrderBy(item => item.String, StringComparer.CurrentCultureIgnoreCase)
            .ToArray();
    }

    #endregion City

}
