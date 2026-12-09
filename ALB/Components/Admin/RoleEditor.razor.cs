using ALB.IdentityModel.Data;
using ALB.IdentityModel.Services;
using ALB.Resources;
using Microsoft.AspNetCore.Components.Forms;

namespace ALB.Components.Admin;

public partial class RoleEditor
{
    private const string SaveErrorLog = "Admin could not save the role.";

    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = null!;
    [Inject] private IUsersRolesService UsersRoles { get; set; } = null!;
    [Parameter] public string? RoleId { get; set; }

    private RoleInputModel Input { get; set; } = new();
    private EditContext? EditorContext { get; set; }
    private string? Error { get; set; }
    private bool Busy { get; set; }
    private bool BuiltInRole { get; set; }

    protected override async Task OnInitializedAsync()
    {
        if (RoleId is not null)
        {
            Input = await UsersRoles.GetRoleByIdAsync(RoleId);
            if (Input.Id is null)
            {
                Error = ErrorMessagesResources.RecordNotFound;
                return;
            }

            BuiltInRole = string.Equals(Input.RoleName, AppOptions.AdminRole, StringComparison.OrdinalIgnoreCase);
        }

        EditorContext = new EditContext(Input);
    }

    private async Task SaveAsync()
    {
        if (Busy || EditorContext?.Validate() != true) return;

        Busy = true;
        Error = null;
        try
        {
            // Отсутствие RoleId означает создание. Исчезнувшая роль остаётся ошибкой редактирования.
            var result = await UsersRoles.SaveRoleAsync(RoleId, Input.RoleName!.Trim(), AppOptions.AdminRole);
            if (!result.Succeeded)
            {
                Error = string.Join(Environment.NewLine, result.Errors.Select(error => error.Description));
                return;
            }

            MudDialog.Close(DialogResult.Ok(true));
        }
        catch (Exception exception)
        {
            Log.LogError(exception, SaveErrorLog);
            Error = ErrorMessagesResources.Error_saving_record;
        }
        finally
        {
            Busy = false;
        }
    }

    private void Cancel() => MudDialog.Cancel();
}
