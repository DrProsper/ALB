using ALB.CommonLibrary.Attributes;

namespace ALB.DataModel.AddressModels;

/// <summary>
/// Справочник регионов, областек внутри страны.
/// </summary>
[Table("Regions")]
[AddINotifyPropertyChangedInterface]
public partial class Region() : AddressObject(AddressObjectType.Region), ICreatable<Region>
{
    [Obsolete("Remove this property after migration from old database.")]
    public int RegionIdOld { get; set; }

    [NotEmpty, JsonIgnore]
    public Country Country { get; set; } = null!;
    public Guid CountryId { get; set; }

    [JsonIgnore]
    public ICollection<City> Cities { get; set; } = new HashSet<City>();

    public static Region Create() => new() { Names = CreateNames() };
}
