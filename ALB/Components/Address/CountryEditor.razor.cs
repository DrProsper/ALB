using ALB.AppModel.Models.AddressModels;
using ALB.Components.Base;
using ALB.DataModel.AddressModels;
using ALB.Services;

namespace ALB.Components.Address;

public partial class CountryEditor : IAsyncDisposable
{
    [Parameter] public Guid Id { get; set; }
    [Parameter] public bool ModeAdd { get; set; }
#nullable disable
    private CountryEditModel EditModel { get; set; }
    private Country Model => EditModel.Data;
    private BaseEditorModal<Country> BaseModal { get; set; }
#nullable restore

    protected override async Task OnInitializedAsync()
    {
        EditModel = new CountryEditModel(Main);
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


