using ALB.AppModel.Models.AddressModels;
using ALB.CommonLibrary;
using ALB.Components.Base;
using ALB.DataModel.AddressModels;

namespace ALB.Components.Address;

public partial class CityEditor : IAsyncDisposable
{
    [Parameter] public Guid Id { get; set; } = Guid.Empty;
    [Parameter] public Guid? CountryId { get; set; }
    [Parameter] public Guid? RegionId { get; set; }

#nullable disable
    private CityEditModel EditModel { get; set; }
    private City Model => EditModel.Data;
    private BaseEditorModal<City> BaseModal { get; set; }
    private IEnumerable<ListItem<Guid>> CityTypeList { get; set; } = [];
    private string? CountryName { get; set; }

#nullable restore

    protected override void OnInitialized()
    {
        EditModel = new CityEditModel(Main, CountryId.GetValueOrDefault(), RegionId.GetValueOrDefault());
    }

    private async Task PrepareEditorAsync()
    {
        CountryName = await EditModel.GetCountryNameAsync();
        EditModel.LockedForSave = string.IsNullOrWhiteSpace(CountryName);
        CityTypeList = await AddressService.CityTypesList(Model.CityTypeId);
        foreach (var name in EditModel.Data.Names)
        {
            name.PropertyChanged += BaseModal.PropertyChanged;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (EditModel != null)
        {
            foreach (var name in EditModel.Data.Names)
            {
                name.PropertyChanged -= BaseModal.PropertyChanged;
            }
            await EditModel.DisposeAsync();
        }

        GC.SuppressFinalize(this);
    }

}


