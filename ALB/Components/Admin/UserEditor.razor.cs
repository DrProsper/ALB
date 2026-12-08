using ALB.DataModel.Users;
using ALB.IdentityModel.Data;
using ALB.IdentityModel.Services;
using ALB.Resources;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Identity;

namespace ALB.Components.Admin;

public partial class UserEditor
{
    [Inject] private IUsersRolesService UsersRoles { get; set; } = null!;
    [CascadingParameter] public IMudDialogInstance MudDialog { get; set; } = null!;
    [Parameter] public ApplicationUser User { get; set; } = new();
    [Parameter] public bool ModeAdd { get; set; }
    [Parameter] public EventCallback UserChanged { get; set; }

    private IReadOnlyCollection<string> RolesList { get; set; } = new List<string>();
    private IReadOnlyCollection<string> SelectedRoles { get; set; } = new List<string>();

    private IEnumerable<IdentityError>? IdentityErrors { get; set; }
    private string? Message => IdentityErrors is null ? null
        : $"{MainResources.Error}: {string.Join(", ", IdentityErrors.Select(error => error.Description))}";

    [SupplyParameterFromForm]
    private UserInputModel Input { get; set; } = null!;

    protected override async Task OnParametersSetAsync()
    {
        Input ??= new UserInputModel();
        Input.Id = User.Id;
        Input.UserName = User.UserName;
        Input.Email = User.Email;
        SelectedRoles = await UsersRoles.GetUserRolesAsync(User.Id);
        RolesList = await UsersRoles.GetAllRoleNamesAsync();
        // populate Input.Roles from SelectedRoles so it travels with Input
        Input.Roles = SelectedRoles?.ToList() ?? new List<string>();
        await base.OnParametersSetAsync();
    }

    private async Task SaveDataClickAsync()
    {
        IdentityErrors = null;
        if (ModeAdd)
        {
            await RegisterUser();
        }
        else
        {
            await UpdateUser();
        }
        if (IdentityErrors is not null && IdentityErrors.Any()) return;

        MudDialog?.Close(DialogResult.Ok(User));
    }

    private void CancelOnClickAsync()
    {
        MudDialog?.Cancel();
    }

    private async Task ChangePassword()
    {
        if (Input.Id != null)
        {
            var res = await UsersRoles.ChangePasswordAsync(Input.Id, Input.Password);
            if (!res.Succeeded)
            {
                IdentityErrors = res.Errors;
                await MessageService.Error(Message ?? ErrorMessagesResources.Error_occured);
            }
            else
            {
                await MessageService.Info("Password is changed.");
            }
        }
    }

    private async Task UpdateUser()
    {
        if (Input.UserName is null) return;

        // ensure Input has latest selected roles
        Input.Roles = SelectedRoles?.ToList() ?? new List<string>();

        var result = await UsersRoles.UpdateUserAsync(Input);
        if (!result.Succeeded)
        {
            IdentityErrors = result.Errors;
            await MessageService.Error(Message ?? ErrorMessagesResources.Error_occured);
            return;
        }

        Log.LogInformation("User is updated.");
    }

    private async Task RegisterUser()
    {
        // ensure Input has selected roles
        Input.Roles = SelectedRoles?.ToList() ?? new List<string>();

        var (res, createdUser) = await UsersRoles.CreateUserAsync(Input);
        if (!res.Succeeded)
        {
            IdentityErrors = res.Errors;
            await MessageService.Error(Message ?? ErrorMessagesResources.Error_occured);
            return;
        }

        User = createdUser ?? new ApplicationUser();
    }
    
    private async Task CreateUserInAlbDatabase(MouseEventArgs arg)
    {
        if (Input.UserName is null) return;

        var user = await UsersRoles.FindUserByIdAsync(Input.Id);

        if (user != null) // Только после проверок, что пользователь существует
        {
            if (Guid.TryParse(user.Id, out var id))
            {
                var db = await Main.AlbDbContextFactory().CreateDbContextAsync();
                if (db.Users.Any(x => x.UserId == id))
                {
                    await MessageService.Error(ErrorMessagesResources.Value_alredy_exist_in_database);
                    return;
                }

                var u = new User
                {
                    UserId = id,
                    UserName = Input.UserName,
                    EMail = Input.Email ?? String.Empty
                };
                db.Users.Add(u);
                try
                {
                    await db.SaveChangesAsync();
                }
                catch (Exception e)
                {
                    await MessageService.Error(e.Message, ErrorMessagesResources.Error_saving_record);
                }
            }
        }

    }
}
