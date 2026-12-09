using ALB.IdentityModel.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace ALB.Components.Account;

internal sealed class AlbSignInManager(
    UserManager<ApplicationUser> userManager,
    IHttpContextAccessor contextAccessor,
    IUserClaimsPrincipalFactory<ApplicationUser> claimsFactory,
    IOptions<IdentityOptions> optionsAccessor,
    ILogger<SignInManager<ApplicationUser>> logger,
    IAuthenticationSchemeProvider schemes,
    IUserConfirmation<ApplicationUser> confirmation)
    : SignInManager<ApplicationUser>(
        userManager, contextAccessor, claimsFactory, optionsAccessor, logger, schemes, confirmation)
{
    // Отключение в Admin должно проверяться при входе и сохранять строку Identity для истории.
    public override Task<bool> CanSignInAsync(ApplicationUser user) =>
        user.IsDeleted ? Task.FromResult(false) : base.CanSignInAsync(user);
}
