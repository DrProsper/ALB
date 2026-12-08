using ALB.AppModel.Models.AddressModels;
using ALB.CommonLibrary;
using ALB.CommonLibrary.Attributes;
using ALB.Components.Base;
using ALB.DataModel.AddressModels;

namespace ALB.Components.Address;

public partial class CityEditor : IAsyncDisposable
{
    [NotEmpty]
    public ListItem<Guid> SelectedCountry { get; set; } = new();
    [Parameter] public Guid Id { get; set; } = Guid.Empty;
    [Parameter] public Guid? CountryId { get; set; }
    [Parameter] public Guid? RegionId { get; set; }

#nullable disable
    //[Inject] protected LayoutService Layout { get; set; }
    private CityEditModel EditModel { get; set; }
    private City Model => EditModel.Data;
    private BaseEditorModal<City> BaseModal { get; set; }
    public IEnumerable<ListItem<Guid>> CityTypeList { get; set; } = Enumerable.Empty<ListItem<Guid>>();

#nullable restore

    protected override async Task OnInitializedAsync()
    {
        EditModel = new CityEditModel(Main, CountryId ??= Guid.Empty, RegionId ??= Guid.Empty);
        CityTypeList = await AddressService.CityTypesList();
        await base.OnInitializedAsync();
    }

    public void SetPropertyChanged()
    {
        foreach (var name in EditModel.Data.Names)
        {
            name.PropertyChanged += BaseModal.PropertyChanged;
        }
    }

    public ValueTask DisposeAsync()
    {
        if (EditModel != null)
        {
            foreach (var name in EditModel.Data.Names)
            {
                name.PropertyChanged -= BaseModal.PropertyChanged;
            }
        }

        GC.SuppressFinalize(this);
        return default;
    }

    private async Task<IEnumerable<ListItem<Guid>>> SearchCountry(string arg, CancellationToken arg2)
    {
        await Task.Delay(5);
        var c = await AddressService.CountryListItemsAsync(arg);
        return c;
    }

}


