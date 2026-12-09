using ALB.DataModel.Services;
using ALB.DataModel.Users;
using ALB.IdentityModel.Data;
using ALB.IdentityModel.Services;
using ALB.Resources;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Identity;

namespace ALB.Components.Admin;

public partial class UserEditor
{
    private const string SaveErrorLog = "Admin could not complete {Operation}.";

    [Inject] private IUsersRolesService UsersRoles { get; set; } = null!;
    [Inject] private IUsersService Profiles { get; set; } = null!;
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = null!;
    [Parameter] public string? UserId { get; set; }

    private UserInputModel Input { get; set; } = new();
    private EditContext? EditorContext { get; set; }
    private IReadOnlyCollection<string> AvailableRoles { get; set; } = [];
    private IReadOnlyCollection<string> SelectedRoles { get; set; } = [];
    private string? Error { get; set; }
    private bool ProfileLinked { get; set; }
    private bool ProfilePending { get; set; }
    private bool Busy { get; set; }
    private bool IsNew => Input.Id is null;

    protected override async Task OnInitializedAsync()
    {
        if (UserId is not null)
        {
            Input = await UsersRoles.GetUserByIdAsync(UserId);
            if (Input.Id is null)
            {
                Error = ErrorMessagesResources.RecordNotFound;
                return;
            }

            ProfileLinked = await Profiles.GetUserByIdentityIdAsync(Input.Id) is not null;
        }

        AvailableRoles = await UsersRoles.GetAllRoleNamesAsync();
        SelectedRoles = Input.Roles;
        EditorContext = new EditContext(Input);
    }

    private Task SaveAsync() => RunAsync(async () =>
    {
        if (EditorContext?.Validate() != true) return;
        if ((IsNew || ProfilePending) && !CanCreateProfile(Input.UserName, Input.Email)) return;

        Input.Roles = SelectedRoles.ToList();

        if (IsNew)
        {
            var (result, createdUser) = await UsersRoles.CreateUserAsync(Input);
            if (!ApplyResult(result) || createdUser is null) return;

            // Identity уже сохранён. Если Alb недоступна, повтор продолжается с выданным Id.
            Input.Id = createdUser.Id;
            Input.Password = string.Empty;
            ProfilePending = true;
            if (!await SaveProfileAsync(createdUser)) return;
        }
        else
        {
            if (!ApplyResult(await UsersRoles.UpdateUserAsync(Input))) return;
            if (ProfilePending && !await LinkProfileAsync()) return;
        }

        MudDialog.Close(DialogResult.Ok(Input.Id));
    });

    private Task CreateProfileAsync() => RunAsync(async () =>
    {
        await LinkProfileAsync();
    });

    private async Task<bool> LinkProfileAsync()
    {
        if (Input.Id is null) return false;

        // Берём имя и почту из сохранённой записи Identity, поскольку редактор может содержать черновик.
        var user = await UsersRoles.FindUserByIdAsync(Input.Id);
        if (user is null)
        {
            Error = ErrorMessagesResources.RecordNotFound;
            return false;
        }

        return await SaveProfileAsync(user);
    }

    private async Task<bool> SaveProfileAsync(ApplicationUser user)
    {
        if (!CanCreateProfile(user.UserName, user.Email)) return false;

        try
        {
            await Profiles.EnsureIdentityProfileAsync(user.Id, user.UserName!, user.Email);
            ProfileLinked = true;
            ProfilePending = false;
            return true;
        }
        catch (Exception exception)
        {
            Log.LogError(exception, SaveErrorLog, nameof(SaveProfileAsync));
            Error = AdminResources.ProfileSaveFailed;
            return false;
        }
    }

    private bool CanCreateProfile(string? name, string? email)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            Error = ErrorMessagesResources.RecordNotFound;
            return false;
        }

        if (name.Length <= User.UserNameMaxLength && (email is null || email.Length <= User.EmailMaxLength))
            return true;

        Error = string.Format(AdminResources.ProfileFieldsTooLong, User.UserNameMaxLength, User.EmailMaxLength);
        return false;
    }

    private Task ChangePasswordAsync() => RunAsync(async () =>
    {
        if (Input.Id is null) return;

        if (ApplyResult(await UsersRoles.ChangePasswordAsync(Input.Id, Input.Password)))
        {
            Input.Password = string.Empty;
            await MessageService.Info(AdminResources.PasswordChanged);
        }
    });

    private bool ApplyResult(IdentityResult result)
    {
        if (result.Succeeded) return true;

        Error = string.Join(Environment.NewLine, result.Errors.Select(error => error.Description));
        return false;
    }

    private async Task RunAsync(Func<Task> operation)
    {
        if (Busy) return;

        Busy = true;
        Error = null;
        try
        {
            await operation();
        }
        catch (Exception exception)
        {
            Log.LogError(exception, SaveErrorLog, nameof(UserEditor));
            Error = ErrorMessagesResources.Error_saving_record;
        }
        finally
        {
            Busy = false;
        }
    }

    private void Cancel() => MudDialog.Cancel();
}
