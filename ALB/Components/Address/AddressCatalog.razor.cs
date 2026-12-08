using ALB.AppModel.Models.AddressModels;
using ALB.CommonLibrary;
using ALB.Components.Base;
using ALB.DataModel.AddressModels;
using ALB.Resources;

namespace ALB.Components.Address;

public partial class AddressCatalog
{
    private bool ShowDeleted { get; set; }

    private CountryListModel? SelectedCountry { get; set; } = new();
    private ListItem<Guid> SelectedRegion { get; set; } = new();
    
    private void SelectedCountryChanged(CountryListModel arg)
    {
        SelectedCountry = arg;
    }
    
    private void SelectedRegionChanged(ListItem<Guid> obj)
    {
        SelectedRegion = obj;
    }
}