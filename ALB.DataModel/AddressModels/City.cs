using ALB.CommonLibrary.Attributes;

namespace ALB.DataModel.AddressModels;

/// <summary>
/// Справочник населенных пунктов
/// </summary>
[AddINotifyPropertyChangedInterface]
[Table(DatabaseTables.Cities)]
public partial class City() : AddressObject(AddressObjectType.City), ICreatable<City>
{
    public int? CityIdOld { get; set; }

    private Guid? regionId;

    /// <summary>
    /// Регион необязателен. Город может быть привязан непосредственно к стране.
    /// </summary>
    [JsonIgnore]
    public Region? Region { get; set; }

    [Display(Name = nameof(AddressResources.Region), ResourceType = typeof(AddressResources))]
    public Guid? RegionId
    {
        get => regionId;
        // Текущие редакторы передают Guid.Empty, когда регион не выбран.
        set => regionId = value == Guid.Empty ? null : value;
    }

    /// <summary>
    /// Страна хранится отдельно от региона. Привязка может быть неизвестна при импорте города.
    /// </summary>
    [JsonIgnore]
    public Country? Country { get; set; }

    [Display(Name = nameof(AddressResources.Country), ResourceType = typeof(AddressResources))]
    public Guid? CountryId { get; set; }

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
    public AddressObject? CityType { get; set; }
    public Guid CityTypeId { get; set; }

    [JsonIgnore] public ICollection<Street> Streets { get; set; } = new HashSet<Street>();

    public static City Create() => new() { Names = CreateNames() };

}
