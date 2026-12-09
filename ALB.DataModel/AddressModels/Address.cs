using ALB.CommonLibrary.Attributes;

namespace ALB.DataModel.AddressModels;

/// <summary>
/// Фактический адрес. Текст сохраняется и при неполных привязках к справочникам.
/// </summary>
[AddINotifyPropertyChangedInterface]
[Table(DatabaseTables.Addresses)]
public partial class Address
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }

    public Guid? CountryId { get; set; }
    public Country? Country { get; set; }
    public Guid? RegionId { get; set; }
    public Region? Region { get; set; }
    public Guid? CityId { get; set; }
    public City? City { get; set; }
    public Guid? StreetId { get; set; }
    public Street? Street { get; set; }

    public LanguageId PrimaryLanguageId { get; set; } = LanguageId.Russian;
    public ICollection<AddressText> Texts { get; set; } = new List<AddressText>();

    /// <summary>
    /// Номер дома сохраняет до 30 символов исходного поля clients.house.
    /// </summary>
    [MaxStringLengh(30)]
    public string House { get; set; } = String.Empty;

    /// <summary>
    /// Остаток адреса
    /// </summary>
    [MaxStringLengh(30)]
    public string AddInfo { get; set; } = String.Empty;

    /// <summary>
    /// Почтовый индекс может отсутствовать в исходном адресе.
    /// </summary>
    [MaxStringLengh(6)]
    public string ZipCode { get; set; } = String.Empty;

}
