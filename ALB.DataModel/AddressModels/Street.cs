using ALB.CommonLibrary.Attributes;

namespace ALB.DataModel.AddressModels;

/// <summary>
/// Справочник улиц
/// </summary>
[AddINotifyPropertyChangedInterface]
[Table(DatabaseTables.Streets)]
public partial class Street() : AddressObject(AddressObjectType.Street)
{
    public int? StreetIdOld { get; set; }

    [NotEmpty, JsonIgnore]
    public City City { get; set; } = null!;
    public Guid CityId { get; set; }

    /// <summary>
    /// Тип улицы. Для старых записей без префикса допустима пустая ссылка.
    /// </summary>
    public AddressObject? StreetType { get; set; }
    public Guid? StreetTypeId { get; set; }
}
