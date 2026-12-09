using ALB.CommonLibrary;
using ALB.Components.Base;
using ALB.IdentityModel.Services;
using ALB.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Text.Encodings.Web;

namespace ALB.Components.Admin;

[Authorize(Roles = AppOptions.AdminRole)]
public partial class AdminRoles
{
    public const string PageRoute = "/AdminRoles";
    private const string DeleteErrorLog = "Admin could not delete the role.";

    [Inject] private IUsersRolesService UsersRoles { get; set; } = null!;

    private BaseDataGridVirtual<IdentityRole> RolesTable { get; set; } = null!;
    private IdentityRole? SelectedRole { get; set; }
    private string? searchString;

    private void ChangeSelectedRole(IdentityRole? role) => SelectedRole = role;

    private void ClearRoleFilter() => SelectedRole = null;

    // Новый объект IdentityRole уже имеет Id. Пустой параметр открывает режим создания.
    private Task AddRow() => OpenEditorAsync(null);

    private Task EditRow() => SelectedRole is { } role ? OpenEditorAsync(role.Id) : Task.CompletedTask;

    private async Task OpenEditorAsync(string? roleId)
    {
        var parameters = new DialogParameters<RoleEditor> { { editor => editor.RoleId, roleId } };
        var dialog = await DialogService.ShowAsync<RoleEditor>(parameters);
        if (await dialog.Result is { Canceled: false })
        {
            ClearRoleFilter();
            await RolesTable.ReloadServerData();
        }
    }

    private async Task DeleteRow()
    {
        var role = SelectedRole;
        if (role is null) return;
        // Confirm отображает форматированный ресурс. Имя роли должно попасть в него как текст.
        var roleName = HtmlEncoder.Default.Encode(role.Name ?? role.Id);
        if (!await MessageService.Confirm(string.Format(MessagesResources.Confirm_to_delete__0_, roleName))) return;

        try
        {
            var result = await UsersRoles.DeleteRoleAsync(role.Id, AppOptions.AdminRole);
            if (!result.Succeeded)
            {
                await MessageService.Error(string.Join(Environment.NewLine, result.Errors));
                return;
            }

            ClearRoleFilter();
            await RolesTable.ReloadServerData();
        }
        catch (Exception exception)
        {
            Log.LogError(exception, DeleteErrorLog);
            await MessageService.Error(ErrorMessagesResources.Error_occured);
        }
    }

    private async Task<GridData<IdentityRole>> ServerData(GridStateVirtualize<IdentityRole> state,
        CancellationToken token, ListOptions listOptions)
    {
        listOptions.SetSearch(nameof(IdentityRole.Name), searchString).SetSort(nameof(IdentityRole.Name));
        var result = await UsersRoles.GetRolesAsync(listOptions, token);
        return new GridData<IdentityRole> { Items = result.Items, TotalItems = result.TotalItems };
    }

    private async Task OnSearch(string text)
    {
        searchString = text;
        ClearRoleFilter();
        await RolesTable.ReloadServerData();
    }
}
