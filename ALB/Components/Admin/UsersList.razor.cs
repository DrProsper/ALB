using ALB.CommonLibrary;
using ALB.Components.Base;
using ALB.DataModel.Users;
using ALB.IdentityModel.Data;
using ALB.IdentityModel.Services;
using ALB.Resources;

using Microsoft.AspNetCore.Authorization;

namespace ALB.Components.Admin;

[Authorize(Roles = AppOptions.AdminRole)]

public partial class UsersList
{
    [CascadingParameter(Name = "UserSettings")] protected UserSettings Settings { get; set; }
    [Inject] private IUsersRolesService UsersRoles { get; set; } = null!;
    //[Inject] public IUserSettingsService UserSettingsService { get; set; } = null!;
    [Parameter] public string? RoleId { get; set;}

    protected override async Task OnParametersSetAsync()
    {
        await DataGrid.ReloadServerData();
        await base.OnParametersSetAsync();
    }

    private ApplicationUser? SelectedRow { get; set; }
    private BaseDataGridVirtual<ApplicationUser> DataGrid { get; set; } = new();
    
    //private bool ShowDeleted { get; set; }
    
    private string? searchString = null;

    private async Task AddRow()
    {
        SelectedRow = new();
        await OpenEditor(SelectedRow, true);
    }

    private async Task EditRow()
    {
        if (SelectedRow != null)
        {
            await OpenEditor(SelectedRow, false);
        }
    }

    private async Task OpenEditor(ApplicationUser user, bool modeAdd)
    {
        var param = new DialogParameters<UserEditor>
        {
            { x => x.User, user },
            { x => x.ModeAdd, modeAdd}
        };
        var dialog = await DialogService.ShowAsync<UserEditor>(param);

        var result = await dialog.Result;
        if (!(result == null || result.Canceled || result.Data == null))
        {
            await DataGrid.ReloadServerData();
        }
    }

    private async Task DeleteRow()
    {
        if (SelectedRow != null)
        {
            if (await MessageService.Confirm(
                    string.Format(MessagesResources.Confirm_to_delete__0_,
                        $"user {SelectedRow.UserName}"), MainResources.Confirmation))
            {
                if (SelectedRow != null)
                {
                    var result = await UsersRoles.DeleteUserAsync(SelectedRow.Id);
                    if (result.Succeeded)
                    {
                        await Refresh();
                    }
                    else
                    {
                        await MessageService.Error(result.ToString());
                    }
                }
            }
        }
        await DataGrid.ReloadServerData();
    }

    private async Task<GridData<ApplicationUser>> ReadData(GridStateVirtualize<ApplicationUser> state,
        CancellationToken token,
        ListOptions listOptions)
    {
        if (token.IsCancellationRequested) return new GridData<ApplicationUser>();

        listOptions = listOptions.SetSearch(["UserName", "Email"], searchString)
            .WithDeleted(Settings.ShowDeletedRecords);
        
        var result = await UsersRoles.GetUsersAsync(RoleId, listOptions);
        
        return new GridData<ApplicationUser> { Items = result.Items, TotalItems = result.TotalItems };
    }

    private async Task OnSearch(string text)
    {
        searchString = text;
        await Refresh();
    }

    private void ChangeSelectedRow(ApplicationUser arg)
    {
        SelectedRow = arg;
    }

    private async Task Refresh()
    {
        await DataGrid.ReloadServerData();
    }
}
