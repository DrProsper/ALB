using ALB.AppModel.Models.AddressModels;
using ALB.Components.Base;
using ALB.DataModel.AddressModels;
using ALB.Services;

namespace ALB.Components.Address;

public partial class RegionEditor : IAsyncDisposable
{
    [Parameter] public Guid Id { get; set; }
    [Parameter] public Guid CountryId { get; set; }

#nullable disable
    [Inject] protected LayoutService Layout { get; set; }
    private RegionEditModel EditModel { get; set; }
    private BaseEditorModal<Region> BaseModal { get; set; }
#nullable restore

    protected override async Task OnInitializedAsync()
    {
        EditModel = new RegionEditModel(Main, CountryId);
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
}


