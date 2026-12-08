namespace ALB.AppModel.Models.AddressModels;

public class CountryListModel
{
    public Guid Id { get; set; } = Guid.Empty;
    public string Name { get; set; } = String.Empty;
    public string ShortName { get; set; } = String.Empty;
    public string PhoneCode { get; set; } = String.Empty;
    public string Flag { get; set; } = String.Empty;
    public bool IsDeleted { get; set; } = false;
}
