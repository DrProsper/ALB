using ALB.CommonLibrary.Attributes;

namespace ALB.DataModel.AddressModels;

/// <summary>
/// Справочник стран
/// </summary>
[Table("Countries")]
[AddINotifyPropertyChangedInterface]
public partial class Country() : AddressObject(AddressObjectType.Country), ICreatable<Country>
{
    [Obsolete("Remove this property after migration from old database.")]
    public int CountryIdOld { get; set; }

    /// <summary>
    /// Сокращение по международному классификатору
    /// </summary>
    [Display(Name = "ShortName", ResourceType = typeof(AddressResources))]
    [NotEmpty, MaxStringLengh(3)]
    public string CountryShort { get; set; } = string.Empty;

    /// <summary>
    /// Телефонный код страны (3 цифры)
    /// </summary>
    [Display(Name = "PhoneCode", ResourceType = typeof(AddressResources))]
    [NotEmpty, MaxStringLengh(3)]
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
