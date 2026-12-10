using System.Security.Claims;

namespace ALB.Components.Pages;

public partial class Home
{
    private bool Loading { get; set; } = true;
    private string Roles { get; set; } = string.Empty;

    protected override async Task OnInitializedAsync()
    {
        Loading = false;
        Roles = await UserInRole();
        await base.OnInitializedAsync();
    }

    private string userName()
    {
        ClaimsPrincipal userState = AuthStateProvider.GetAuthenticationStateAsync().Result.User;
        if (!(userState.Identity?.IsAuthenticated ?? false))
        {
            return "Not Logged";
        }
        else
        {
            return userState.Identity.Name ?? "Empty";
        }
    }

    private async Task<string> UserInRole()
    {
        var user = UserManager.FindByNameAsync(userName()).Result;
        if (user is null) return "No RoleId";
        var t = new CancellationToken(false);
        var roles = string.Join(",", await UserManager.GetRolesAsync(user));
        return roles;
    }
}
