using ALB.CommonLibrary.Attributes;

namespace ALB.DataModel.AddressModels;

/// <summary>
/// Справочник стран
/// </summary>
[Table(DatabaseTables.Countries)]
[AddINotifyPropertyChangedInterface]
public partial class Country() : AddressObject(AddressObjectType.Country), ICreatable<Country>
{
    public int? CountryIdOld { get; set; }

    /// <summary>
    /// Сокращение по международному классификатору
    /// </summary>
    [Display(Name = nameof(AddressResources.ShortName), ResourceType = typeof(AddressResources))]
    [MaxStringLengh(3)]
    public string CountryShort { get; set; } = string.Empty;

    /// <summary>
    /// Телефонный код страны. Исходный справочник допускает до четырёх символов.
    /// </summary>
    [Display(Name = nameof(AddressResources.PhoneCode), ResourceType = typeof(AddressResources))]
    [MaxStringLengh(4)]
    public string PhoneCode { get; set; } = string.Empty;

    /// <summary>
    /// Флаг страны в формате SVG
    /// </summary>
    public string Flag { get; set; } = string.Empty;

    /// <summary>
    /// Коллекция регионов в стране
    /// </summary>
    [JsonIgnore]
    public ICollection<Region> Regions { get; set; } = new HashSet<Region>();


    /// <summary>
    /// Создает объект и нужное количество записей в <see cref="AddressObjectName"/>
    /// эквивалентно количеству языков в системе
    /// </summary>
    /// <returns><see cref="Country"/></returns>
    public static Country Create() => new() { Names = CreateNames() };
}
