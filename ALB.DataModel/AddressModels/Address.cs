using ALB.CommonLibrary.Attributes;

namespace ALB.DataModel.AddressModels;

/// <summary>
/// Справочник адресов, пригодится для клиентов, поставщиков, контактов и т.д.
/// </summary>
[AddINotifyPropertyChangedInterface]
[Table("Addresses")]
public partial class Address
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }

    [NotEmpty]
    public Country Country { get; set; } = null!;

    public Region? Region { get; set; }

    [NotEmpty]
    public City City { get; set; } = null!;

    public Street? Street { get; set; }

    /// <summary>
    /// Дом #
    /// </summary>
    [MaxStringLengh(10)]
    public string House { get; set; } = String.Empty;

    /// <summary>
    /// Остаток адреса
    /// </summary>
    [MaxStringLengh(30)]
    public string AddInfo { get; set; } = String.Empty;

    /// <summary>
    /// Индекс
    /// </summary>
    [NotEmpty, MaxStringLengh(6)]
    public string ZipCode { get; set; } = String.Empty;

}
