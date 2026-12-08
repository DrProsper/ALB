using ALB.CommonLibrary;
using ALB.Components.Base;
using ALB.IdentityModel.Services;
using ALB.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace ALB.Components.Admin;

[Authorize(Roles = AppOptions.AdminRole)]
public partial class AdminRoles
{
    [Inject] private IUsersRolesService UsersRoles { get; set; } = null!;
    private IdentityRole? SelectedRole { get; set; }

    private string? searchString = null;
#nullable disable
    private BaseDataGridVirtual<IdentityRole> RolesTable { get; set; }
    public UsersList Users { get; set; }
#nullable restore
    private ListOptions ListOptions { get; set; } = new(true);

    private void ChangeSelectedRole(IdentityRole arg)
    {
        SelectedRole = arg;
    }

    private async Task Addrow()
    {
        await OpenEditor(new IdentityRole());
    }

    private async Task EditRow()
    {
        await OpenEditor(SelectedRole);
    }

    private async Task OpenEditor(IdentityRole? role)
    {
        var param = new DialogParameters<RoleEditor> { { x => x.RoleId, role?.Id } };
        var dialog = await DialogService.ShowAsync<RoleEditor>(param);
        var result = await dialog.Result;
        if (!(result == null || result.Canceled || result.Data == null))
        {
            await Refresh();
        }
    }

    private async Task DeleteRow()
    {
        if (SelectedRole is null) return;
        if (await MessageService.Confirm(
                    string.Format(MessagesResources.Confirm_to_delete__0_,
                        $"Role: \"{SelectedRole.Name}\""), MainResources.Confirmation))
        {
            var result = await UsersRoles.DeleteRoleAsync(SelectedRole.Id);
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

    private async Task<GridData<IdentityRole>> ServerData(GridStateVirtualize<IdentityRole> state,
        CancellationToken token,
        ListOptions listOptions)
    {
        if (token.IsCancellationRequested) return new GridData<IdentityRole>();
        listOptions = listOptions.SetSearch("Name", searchString).SetSort("Name");
        
        var result = await UsersRoles.GetRolesAsync(listOptions);
        
        return new GridData<IdentityRole> { Items = result.Items, TotalItems = result.TotalItems };
    }

    private async Task Refresh()
    {
        await RolesTable.ReloadServerData();
    }

    private async Task OnSearch(string text)
    {
        searchString = text;
        await Refresh();
    }
}
