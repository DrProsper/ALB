using ALB.CommonLibrary;
using ALB.Components.Base;
using ALB.DataModel.Users;
using ALB.IdentityModel.Data;
using ALB.IdentityModel.Services;
using ALB.Resources;
using System.Text.Encodings.Web;

namespace ALB.Components.Admin;

public partial class UsersList
{
    private const string AccountStateErrorLog = "Admin could not change account status.";

    [CascadingParameter(Name = nameof(UserSettings))] private UserSettings? Settings { get; set; }
    [Inject] private IUsersRolesService UsersRoles { get; set; } = null!;
    [Parameter] public string? RoleId { get; set; }

    private BaseDataGridVirtual<ApplicationUser> DataGrid { get; set; } = null!;
    private ApplicationUser? SelectedRow { get; set; }
    private string? searchString;
    private (string? RoleId, bool ShowDeleted)? lastFilter;
    private bool reloadPending;
    private string AccountAction => SelectedRow?.IsDeleted == true
        ? AdminResources.EnableAccount
        : AdminResources.DisableAccount;

    protected override void OnParametersSet()
    {
        var filter = (RoleId, Settings?.ShowDeletedRecords == true);
        if (lastFilter is { } previous && previous != filter)
        {
            SelectedRow = null;
            reloadPending = true;
        }

        lastFilter = filter;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        // При первом рендере виртуальная таблица читает данные сама. Обновления идут после установки @ref.
        if (!reloadPending) return;

        reloadPending = false;
        await DataGrid.ReloadServerData();
    }

    private Task AddRow() => OpenEditorAsync(null);

    private Task EditRow() => SelectedRow is { } user ? OpenEditorAsync(user.Id) : Task.CompletedTask;

    private async Task OpenEditorAsync(string? userId)
    {
        var parameters = new DialogParameters<UserEditor> { { editor => editor.UserId, userId } };
        var dialog = await DialogService.ShowAsync<UserEditor>(parameters);
        await dialog.Result;

        // Аккаунт может сохраниться до ошибки в другой базе при создании его профиля.
        SelectedRow = null;
        await DataGrid.ReloadServerData();
    }

    private async Task ChangeAccountStateAsync()
    {
        var user = SelectedRow;
        if (user is null) return;
        if (!await MessageService.Confirm(HtmlEncoder.Default.Encode(user.UserName ?? user.Id), AccountAction)) return;

        try
        {
            var result = await UsersRoles.SetUserDisabledAsync(user.Id, !user.IsDeleted);
            if (!result.Succeeded)
            {
                await MessageService.Error(string.Join(Environment.NewLine, result.Errors));
                return;
            }

            SelectedRow = null;
            await DataGrid.ReloadServerData();
        }
        catch (Exception exception)
        {
            Log.LogError(exception, AccountStateErrorLog);
            await MessageService.Error(ErrorMessagesResources.Error_occured);
        }
    }

    private async Task<GridData<ApplicationUser>> ReadData(GridStateVirtualize<ApplicationUser> state,
        CancellationToken token, ListOptions listOptions)
    {
        listOptions.SetSearch([nameof(ApplicationUser.UserName), nameof(ApplicationUser.Email)], searchString)
            .WithDeleted(Settings?.ShowDeletedRecords == true);

        var result = await UsersRoles.GetUsersAsync(RoleId, listOptions, token);
        return new GridData<ApplicationUser> { Items = result.Items, TotalItems = result.TotalItems };
    }

    private async Task OnSearch(string text)
    {
        searchString = text;
        SelectedRow = null;
        await DataGrid.ReloadServerData();
    }

    private void ChangeSelectedRow(ApplicationUser? user) => SelectedRow = user;
}
