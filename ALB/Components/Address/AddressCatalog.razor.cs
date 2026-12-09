using ALB.AppModel.Models.AddressModels;
using ALB.CommonLibrary;

namespace ALB.Components.Address;

public partial class AddressCatalog
{
    private CountryListModel? SelectedCountry { get; set; }
    private ListItem<Guid>? SelectedRegion { get; set; }
    private ListItem<Guid>? SelectedCity { get; set; }

    protected override async Task OnInitializedAsync()
    {
        var country = await AddressAppService.GetDefaultCountryAsync();
        if (SelectedCountry is null)
            SelectedCountryChanged(country);
    }

    private void SelectedCountryChanged(CountryListModel? country)
    {
        if (SelectedCountry?.Id != country?.Id)
        {
            SelectedRegion = null;
            SelectedCity = null;
        }
        SelectedCountry = country;
    }

    private void SelectedRegionChanged(ListItem<Guid>? region)
    {
        if (SelectedRegion?.Id != region?.Id)
            SelectedCity = null;
        SelectedRegion = region;
    }

    private void ClearRegion() => SelectedRegionChanged(null);
    private void SelectedCityChanged(ListItem<Guid>? city) => SelectedCity = city;
}
