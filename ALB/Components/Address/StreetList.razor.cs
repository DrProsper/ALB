using ALB.AppModel.Models.AddressModels;
using ALB.CommonLibrary;
using ALB.Components.Base;
using ALB.DataModel.Users;
using ALB.Resources;
using ALB.IdentityModel.Services;
using Microsoft.AspNetCore.Components.Authorization;
using System.Text.Encodings.Web;

namespace ALB.Components.Address;

public partial class StreetList
{
    private const string StateErrorLog = "The street state could not be changed.";

    [Parameter] public Guid CityId { get; set; }
    [Inject] private AuthenticationStateProvider Authentication { get; set; } = null!;
    private bool CanEdit { get; set; }
    protected override async Task OnInitializedAsync() =>
        CanEdit = DirectoryRights.Allows((await Authentication.GetAuthenticationStateAsync()).User, DirectoryRights.EditAddress);
    [CascadingParameter(Name = nameof(UserSettings))] private UserSettings? Settings { get; set; }

    private BaseDataGridVirtual<StreetListRow> Grid { get; set; } = null!;
    private StreetListRow? Selected { get; set; }
    private bool? showDeleted;
    private bool refreshPending;
    private string? search;

    protected override void OnParametersSet()
    {
        var flag = Settings?.ShowDeletedRecords == true;
        if (showDeleted.HasValue && showDeleted != flag)
        {
            Selected = null;
            refreshPending = true;
        }
        showDeleted = flag;
    }

    protected override Task OnAfterRenderAsync(bool firstRender)
    {
        if (!refreshPending) return Task.CompletedTask;
        refreshPending = false;
        return Grid.ReloadServerData();
    }

    private async Task<GridData<StreetListRow>> ReadAsync(GridStateVirtualize<StreetListRow> state, CancellationToken token, ListOptions options)
    {
        var result = await AddressAppService.GetStreetsAsync(CityId, search, showDeleted == true, options, token);
        return new GridData<StreetListRow> { Items = result.Items, TotalItems = result.TotalItems };
    }

    private Task AddAsync() => OpenEditorAsync(null);
    private Task EditAsync() => Selected is { } row ? OpenEditorAsync(row.Id) : Task.CompletedTask;

    private async Task OpenEditorAsync(Guid? id)
    {
        var parameters = new DialogParameters<StreetEditor> { { editor => editor.CityId, CityId }, { editor => editor.StreetId, id } };
        var dialog = await DialogService.ShowAsync<StreetEditor>(parameters);
        if (await dialog.Result is { Canceled: false })
        {
            Selected = null;
            await Grid.ReloadServerData();
        }
    }

    private async Task ChangeStateAsync()
    {
        if (Selected is not { } row) return;
        var format = row.IsDeleted ? DirectoryResources.ConfirmRestore : MessagesResources.Confirm_to_delete__0_;
        if (!await MessageService.Confirm(string.Format(format, HtmlEncoder.Default.Encode(row.Name)))) return;

        try
        {
            await AddressAppService.SetStreetDeletedAsync(row.Id, !row.IsDeleted);
            Selected = null;
            await Grid.ReloadServerData();
        }
        catch (InvalidOperationException exception)
        {
            await MessageService.Error(HtmlEncoder.Default.Encode(exception.Message));
        }
        catch (Exception exception)
        {
            Log.LogError(exception, StateErrorLog);
            await MessageService.Error(ErrorMessagesResources.Error_saving_record);
        }
    }

    private Task SearchAsync(string value)
    {
        search = value;
        Selected = null;
        return Grid.ReloadServerData();
    }

    private void Select(StreetListRow? row) => Selected = row;
}
