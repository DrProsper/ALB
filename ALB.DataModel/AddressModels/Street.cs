using ALB.CommonLibrary.Attributes;

namespace ALB.DataModel.AddressModels;

/// <summary>
/// Справочник улиц
/// </summary>
[AddINotifyPropertyChangedInterface]
[Table("Streets")]
public partial class Street() : AddressObject(AddressObjectType.Street)
{
    [Obsolete("Remove this property after migration from old database.")]
    public int StreetIdOld { get; set; }

    [NotEmpty, JsonIgnore]
    public City City { get; set; } = null!;

    /// <summary>
    /// ул. пер. пр. шоссе
    /// </summary>
    public AddressObject? StreetType { get; set; } = new(AddressObjectType.StreetType);
}
