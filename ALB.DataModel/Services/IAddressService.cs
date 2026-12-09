using ALB.CommonLibrary;

namespace ALB.DataModel.Services;

public interface IAddressService
{
    /// <summary>
    /// Показывает удаленные записи, по-умолчанию не показывает.
    /// </summary>
    IAddressService WithDeleted();

    #region Country

    /// <summary>
    /// Объект <see cref="AddressModels.Country"/> по коду
    /// </summary>
    /// <param name="id">Код страны</param>
    /// <param name="withNames">Включая все названия страны</param>
    /// <returns></returns>
    Country? Country(Guid id, bool withNames = false);

    /// <summary>
    /// Объект <see cref="AddressModels.Country"/> по коду
    /// </summary>
    /// <param name="db">Context для последующего отслеживания и сохранения сущности</param>
    /// <param name="id">Код страны</param>
    /// <param name="withNames">Включая все названия страны</param>
    /// <returns></returns>
    Country? Country(AlbDbContext db, Guid id, bool withNames = false);

    /// <summary>
    /// Объект <see cref="AddressModels.Country"/> по коду
    /// </summary>
    /// <param name="id">Код страны</param>
    /// <param name="withNames">Включая все названия страны</param>
    /// <returns></returns>
    Task<Country?> CountryAsync(Guid id, bool withNames = false);

    /// <summary>
    /// Объект <see cref="AddressModels.Country"/> по коду
    /// </summary>
    /// <param name="db">Context для последующего отслеживания и сохранения сущности</param>
    /// <param name="id">Код страны</param>
    /// <param name="withNames">Включая все названия страны</param>
    /// <returns></returns>
    Task<Country?> CountryAsync(AlbDbContext db, Guid id, bool withNames = false);

    /// <summary>
    /// Наименование страны на указанном языке.<br/>
    /// Если <paramref name="language"/> = <paramref name="language.None"/>,
    /// то берем текущий язык приложения.
    /// </summary>
    /// <param name="id">Код страны</param>
    /// <param name="language">Язык</param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    string CountryName(Guid id, Language language);

    /// <summary>
    /// Наименование страны на указанном языке.<br/>
    /// Если <paramref name="language"/> is null,
    /// то берем текущий язык приложения.
    /// </summary>
    /// <param name="id">Код страны</param>
    /// <param name="language">Язык</param>
    Task<string> CountryNameAsync(Guid id, Language language);

    /// <summary>
    /// Возвращает список стран
    /// </summary>
    /// <param name="searchName">Строка поиска наименования</param>
    Task<IEnumerable<ListItem<Guid>>> CountryListItemsAsync(string searchName = "");

    Task<int> DeleteCountryAsync(Guid id, bool forceDelete = false);
    #endregion Country

    #region Region
    /// <summary>
    /// Объект <see cref="AddressModels.Region"/> по коду
    /// </summary>
    /// <param name="id">Код региона</param>
    /// <param name="withNames">Включая все названия региона</param>
    /// <returns></returns>
    Region? Region(Guid id, bool withNames = false);

    /// <summary>
    /// Объект <see cref="AddressModels.Region"/> по коду
    /// </summary>
    /// <param name="db">Context для последующего отслеживания и сохранения сущности</param>
    /// <param name="id">Код региона</param>
    /// <param name="withNames">Включая все названия региона</param>
    /// <returns></returns>
    Region? Region(AlbDbContext db, Guid id, bool withNames = false);

    /// <summary>
    /// Объект <see cref="AddressModels.Region"/> по коду
    /// </summary>
    /// <param name="id">Код региона</param>
    /// <param name="withNames">Включая все названия региона</param>
    /// <returns></returns>
    Task<Region?> RegionAsync(Guid id, bool withNames = false);

    /// <summary>
    /// Объект <see cref="AddressModels.Region"/> по коду
    /// </summary>
    /// <param name="db">Context для последующего отслеживания и сохранения сущности</param>
    /// <param name="id">Код региона</param>
    /// <param name="withNames">Включая все названия региона</param>
    /// <returns></returns>
    Task<Region?> RegionAsync(AlbDbContext db, Guid id, bool withNames = false);

    Task<IEnumerable<ListItem<Guid>>> RegionListAsync(Guid id, ListOptions options);

    Task<int> RegionListCountAsync(Guid id, ListOptions options);

    Task<int> DeleteRegionAsync(Guid id, bool forceDelete = false);
    #endregion Region

    #region City
    /// <summary>
    /// Объект <see cref="AddressModels.City"/> по коду
    /// </summary>
    /// <param name="id">Код города</param>
    /// <param name="withNames">Включая все названия города</param>
    /// <returns></returns>
    City? City(Guid id, bool withNames = false);

    /// <summary>
    /// Объект <see cref="AddressModels.City"/> по коду
    /// </summary>
    /// <param name="db">Context для последующего отслеживания и сохранения сущности</param>
    /// <param name="id">Код города</param>
    /// <param name="withNames">Включая все названия города</param>
    /// <returns></returns>
    City? City(AlbDbContext db, Guid id, bool withNames = false);

    /// <summary>
    /// Объект <see cref="AddressModels.City"/> по коду
    /// </summary>
    /// <param name="id">Код города</param>
    /// <param name="withNames">Включая все названия города</param>
    /// <returns></returns>
    Task<City?> CityAsync(Guid id, bool withNames = false);

    /// <summary>
    /// Объект <see cref="AddressModels.City"/> по коду
    /// </summary>
    /// <param name="db">Context для последующего отслеживания и сохранения сущности</param>
    /// <param name="id">Код города</param>
    /// <param name="withNames">Включая все названия города</param>
    /// <returns></returns>
    Task<City?> CityAsync(AlbDbContext db, Guid id, bool withNames = false);

    Task<IEnumerable<ListItem<Guid>>> CityListAsync(Guid id, Guid? regionId, ListOptions options);

    Task<int> CityListCountAsync(Guid countryId, Guid? regionId, ListOptions options);

    Task<int> DeleteCityAsync(Guid id, bool forceDelete = false);

    Task<IEnumerable<ListItem<Guid>>> CityTypesList(Guid selectedTypeId = default);

    #endregion City
    
}
