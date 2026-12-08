using ALB.CommonLibrary.Attributes;

namespace ALB.DataModel.AddressModels;

/// <summary>
/// Справочник населенных пунктов
/// </summary>
[AddINotifyPropertyChangedInterface]
[Table("Cities")]
public partial class City() : AddressObject(AddressObjectType.City), ICreatable<City>
{
    [Obsolete("Remove this property after migration from old database.")]
    public int CityIdOld { get; set; }

    /// <summary>
    /// Регион, может отсутствовать, если
    /// это столица или областной центр
    /// См   <see cref="Region"/>`
    /// </summary>
    [JsonIgnore]
    public Region? Region { get; set; }

    [Display(Name = "Region", ResourceType = typeof(AddressResources))]
    [NotEmpty]
    public Guid RegionId { get; set; }

    /// <summary>
    /// Код страны, особенно необходим,
    /// когда нет региона (столица или областной центр)
    /// </summary>
    [NotEmpty, JsonIgnore]
    public Country Country { get; set; } = new();

    [Display(Name = "Country", ResourceType = typeof(AddressResources))]
    [NotEmpty]
    public Guid CountryId { get; set; }

    /// <summary>
    /// Индекс, предлагается при выборе нас. пункта
    /// В городе может быть несколько индексов,
    /// поэтому в справочнике адресов хранится реальный индекс
    /// </summary>
    [MaxStringLengh(6)]
    public string Zipcode { get; set; } = string.Empty;

    /// <summary>
    /// Тел. код
    /// </summary>
    [MaxStringLengh(6)]
    public string PhoneCode { get; set; } = string.Empty;

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public AddressObject? CityType { get; set; } = new(AddressObjectType.CityType);
    public Guid CityTypeId { get; set; }

    [JsonIgnore] public ICollection<Street> Streets { get; set; } = new HashSet<Street>();

    public static City Create() => new() { Names = CreateNames() };

}
