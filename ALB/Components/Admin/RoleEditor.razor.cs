using ALB.Resources;
using Microsoft.AspNetCore.Identity;
using ALB.IdentityModel.Data;
using ALB.IdentityModel.Services;

namespace ALB.Components.Admin;

public partial class RoleEditor
{
    [CascadingParameter] public IMudDialogInstance? MudDialog { get; set; }
    
    [Inject] private IUsersRolesService UsersRoles { get; set; } = null!;
    [Inject] private RoleManager<IdentityRole> RoleManager { get; set; } = null!;
    [Parameter] public string? RoleId { get; set; }

    private MudForm? Form { get; set; }
    private RoleInputModel Model { get; set; } = new();
    
    private string[] errors = [];
    private bool success = true;
    private List<string> IdentityErrors { get; set; } = [];
    private string? Message => IdentityErrors.Count == 0 ? null
        : $"{MainResources.Error}: {string.Join(", ", IdentityErrors.Select(x => x))}";

    protected override async Task OnParametersSetAsync()
    {
        if (RoleId != null)
        {
            Model = await UsersRoles.GetRoleByIdAsync(RoleId);
            if (Model.Id is null) IdentityErrors.Add(ErrorMessagesResources.RecordNotFound);
        }
        await base.OnParametersSetAsync();
    }

    private async Task SaveDataClickAsync()
    {
        IdentityErrors.Clear();

        if (Model.Id is null)
        {
            if (! string.IsNullOrWhiteSpace(Model.RoleName))
            {
                if (await RoleManager.FindByNameAsync(Model.RoleName) is null)
                {
                    var role = new IdentityRole(Model.RoleName);
                    var res = await RoleManager.CreateAsync(role);
                    if (!res.Succeeded)
                    {
                        IdentityErrors.Add(res.ToString());
                    }
                }
                else
                {
                    IdentityErrors.Add(ErrorMessagesResources.RecordNotFound);
                }
            }
        }
        else
        {
            var role = await RoleManager.FindByIdAsync(Model.Id);
            if (role != null)
            {
                var res = await RoleManager.SetRoleNameAsync(role, Model.RoleName);
                if (res.Succeeded)
                {
                    var res2 = await RoleManager.UpdateAsync(role);
                    if (!res2.Succeeded) IdentityErrors.Add(res2.ToString());
                }
                else
                {
                    IdentityErrors.Add(res.ToString());
                }
            }
            else
            {
                IdentityErrors.Add(ErrorMessagesResources.RecordNotFound);
            }
        }

        if (IdentityErrors.Count == 0)
        {
            success = true;
            MudDialog?.Close(DialogResult.Ok(Model));
        }

        errors = IdentityErrors.ToArray();
        await Form?.Validate()!;
    }

    private void CancelOnClickAsync()
    {
        MudDialog?.Cancel();
    }
}
