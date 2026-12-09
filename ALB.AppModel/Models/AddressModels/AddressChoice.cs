using ALB.DataModel.AddressModels;

namespace ALB.AppModel.Models.AddressModels;

public sealed class AddressChoice
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public Guid? CountryId { get; init; }
    public Guid? RegionId { get; init; }
    public Guid? CityId { get; init; }
    public string? Postcode { get; init; }
    public string? PhoneCode { get; init; }
}

public sealed record AddressSelection(Address Address, string? CountryPhoneCode, string? AreaPhoneCode);
