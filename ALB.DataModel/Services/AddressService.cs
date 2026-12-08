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
        DbContext = await dbContextFactory.CreateDbContextAsync();
        var list = from x in DbContext.Countries
                   from y in x.Names
                   where y.LanguageId == langService.CurrentLanguageId &&
                         EF.Functions.ILike(y.Name, searchName.ToIlike())
                   select new ListItem<Guid>(y.Id, y.Name);
        /*
        if (!String.IsNullOrEmpty(searchName))
        {
            list = list.Where(c => ));
        }
        */
        var u = await list.ToListAsync();
        return u;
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
        throw new NotImplementedException();
    }
    public async Task<string> CountryNameAsync(Guid id, Language language)
    {
        throw new NotImplementedException();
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

        //options.SortColumn ??= "String";
        var cities = await CityListQuery(countryId, regionId, options)
            .GetPage(options)
            .AsNoTracking()
            .ToListAsync();
        return cities;
    }

    public async Task<int> CityListCountAsync(Guid countryId, Guid? regionId, ListOptions options)
    {
        if (countryId == Guid.Empty) return 0;
        return await CityListQuery(countryId, regionId, options).CountAsync();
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

    private IQueryable<ListItem<Guid>> CityListQuery(Guid countryId, Guid? regionId, ListOptions options)
    {
        var languageId = langService.CurrentLanguageId;

        DbContext = dbContextFactory.CreateDbContext();
        IQueryable<ListItem<Guid>> queryable;

        // при поиске региона не учитываем страну
        if (string.IsNullOrEmpty(options.SearchString))
        {
            queryable = from city in DbContext.Cities
                        from name in city.Names
                        where city.CountryId == countryId
                              && (regionId == null || city.RegionId == regionId)
                              && name.LanguageId == languageId
                              && (!city.IsDeleted || city.IsDeleted == IncludeDeleted)
                        orderby name.Name
                        select new ListItem<Guid>(city.Id, name.Name);
        }
        else
        {
            queryable = from city in DbContext.Cities
                        from name in city.Names
                        where city.CountryId == countryId
                              && name.LanguageId == languageId  
                              && EF.Functions.ILike(name.Name, options.SearchString.ToIlike())
                              && (!city.IsDeleted || city.IsDeleted == IncludeDeleted)
                        orderby name.Name
                        select new ListItem<Guid>(city.Id, name.Name);
        }
        return queryable;
    }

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

    public async Task<IEnumerable<ListItem<Guid>>> CityTypesList()
    {
        var languageId = langService.CurrentLanguageId;

        DbContext = await dbContextFactory.CreateDbContextAsync();

        var queryable = from cityType in DbContext.AddressObjects
                        from name in cityType.Names
                        where name.LanguageId == languageId
                              && !cityType.IsDeleted
                              && cityType.ObjectType == AddressObjectType.CityType
                        orderby name.Name
                        select new ListItem<Guid>(cityType.Id, name.Name);
        return await queryable.AsNoTracking()
            .ToListAsync();
    }

    #endregion City

}
