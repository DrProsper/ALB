using ALB.CommonLibrary;
using ALB.Components.Base;
using ALB.Resources;

namespace ALB.Components.Address;

public partial class RegionList
{

    [Parameter] public Guid? CountryId { get; set; }
    [Parameter] public ListItem<Guid>? SelectedRegion { get; set; }
    [Parameter] public EventCallback<ListItem<Guid>> SelectedRowChanged { get; set; }

    private BaseDataGridVirtual<ListItem<Guid>> RegionsTable { get; set; } = new();

    protected override async Task OnParametersSetAsync()
    {
        await RegionsTable.ReloadServerData();
        await base.OnParametersSetAsync();
    }

    private async Task NewRegion()
    {
        await OpenEditor(Guid.Empty);
    }

    private async Task EditRegion()
    {
        if (SelectedRegion != null)
        {
            await OpenEditor(SelectedRegion.Id);
        }
    }

    private async Task OpenEditor(Guid id)
    {
        if (CountryId is not { } countryId || countryId == Guid.Empty) return;

        // Типизированный параметр диалога ожидает Guid. Преобразование в Guid? меняет форму выражения.
        var parameters = new DialogParameters<RegionEditor>
        {
            { x => x.Id, id },
            { x => x.CountryId, countryId }
        };

        var dialog = await DialogService.ShowAsync<RegionEditor>(parameters);

        var result = await dialog.Result;
        if (!(result == null || result.Canceled || result.Data == null)) // Сохранили результат
        {
            await RegionsTable.ReloadServerData();
        }
    }

    private string SelectedRowClassFunc(ListItem<Guid> element, int rowNumber)
    {
        if (SelectedRegion == null || SelectedRegion.Id != element.Id)
        {
            return string.Empty;
        }
        return "selected";
    }

    private async Task DeleteRegion()
    {
        if (SelectedRegion != null)
        {
            string message = string.Format(MessagesResources.Confirm_to_delete__0_, SelectedRegion.String);
            if (await MessageService.Confirm(message))
            {
                await AddressService.DeleteRegionAsync(SelectedRegion.Id);
                await RegionsTable.ReloadServerData();
            }
        }
    }

    private async Task ChangeSelectedRegion(ListItem<Guid> arg)
    {
        SelectedRegion = arg;
        await SelectedRowChanged.InvokeAsync(arg);
    }

    private async Task<GridData<ListItem<Guid>>> ReadData(GridStateVirtualize<ListItem<Guid>> state, 
        CancellationToken token, ListOptions listOptions)
    {
        if (token.IsCancellationRequested) return new GridData<ListItem<Guid>>();
        //listOptions = listOptions.SetSearch(["UserName", "Email"], searchString).WithDeleted(ShowDeleted);

        var result = await AddressAppService.GetRegionsListAsync(CountryId, listOptions);

        return new GridData<ListItem<Guid>> { Items = result.Items, TotalItems = result.TotalItems };

    }
}
