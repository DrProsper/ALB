using ALB.AppModel.Models.AddressModels;
using ALB.CommonLibrary;
using ALB.Components.Base;
using ALB.Resources;

namespace ALB.Components.Address;

public partial class CountryList
{
    [Parameter] public CountryListModel? SelectedCountry { get; set; } = new();
    [Parameter] public EventCallback<CountryListModel> SelectedRowChanged { get; set; }

#nullable disable
    private BaseDataGridVirtual<CountryListModel> CountryLisTable { get; set; }
#nullable restore
    private bool ShowDeleted { get; set; }

    private string searchString = String.Empty;

    private async Task NewCountryEditor()
    {
        await OpenCountryEditor(Guid.Empty, true);
    }

    private async Task EditCountry()
    {
        if (SelectedCountry == null) return;

        if (SelectedCountry.Id != Guid.Empty)
        {
            await OpenCountryEditor(SelectedCountry.Id, false);
        }
    }

    private async Task OpenCountryEditor(Guid id, bool modeAdd)
    {
        var parameters = new DialogParameters<CountryEditor>
        {
            { x => x.Id, id },
            { x => x.ModeAdd, modeAdd}
        };

        var dialog = await DialogService.ShowAsync<CountryEditor>(parameters);

        var result = await dialog.Result;
        if (!(result == null || result.Canceled || result.Data == null))
        {
            await CountryLisTable.ReloadServerData();
        }
    }

    private string SelectedRowClassFunc(CountryListModel element, int rowNumber)
    {
        if (SelectedCountry?.Id == null || SelectedCountry.Id != element.Id)
        {
            return string.Empty;
        }

        return "selected";
    }

    private async Task DeleteCountry()
    {
        await MessageService.Info(MessagesResources.Under_construction);
    }
    
    private async Task OnSearch(string text)
    {
        searchString = text;
        await Refresh();
    }

    private async Task Refresh()
    {
        await CountryLisTable.ReloadServerData();
    }

    private async Task<GridData<CountryListModel>> ReadData(GridStateVirtualize<CountryListModel> state,
        CancellationToken token,
        ListOptions listOptions)
    {
        if (token.IsCancellationRequested) return new GridData<CountryListModel>();
        
        listOptions = listOptions.SetSearch([nameof(CountryListModel.Name)], searchString)
            .SetSort(nameof(CountryListModel.Name))
            .WithDeleted(ShowDeleted);

        var result = await AddressAppService.GetCountryListAsync(listOptions);

        return new GridData<CountryListModel> { Items = result.Items, TotalItems = result.TotalItems };
    }

    private void ChangeSelectedCountry(CountryListModel arg)
    {
        SelectedCountry = arg;
        SelectedRowChanged.InvokeAsync(arg);
    }
}

