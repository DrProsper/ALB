using ALB.DataModel.Data;
using ALB.DataModel.Users;
using ALB.DataModel.Services;

using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

using System.Security.Claims;

namespace ALB.AppModel.Services.Users;

public class AuthUser(
    AuthenticationStateProvider authStateProvider,
    IOptions<IdentityOptions> identityOptions,
    IUsersService users,
    IDbContextFactory<AlbDbContext> contextFactory) : IAuthUser
{
    public async Task<User?> GetUserAsync()
    {
        var principal = (await authStateProvider.GetAuthenticationStateAsync()).User;
        if (principal.Identity?.IsAuthenticated != true) return null;

        // Claim содержит стабильный ApplicationUser.Id и сохраняется при смене логина.
        var identityId = principal.FindFirstValue(identityOptions.Value.ClaimsIdentity.UserIdClaimType);
        if (string.IsNullOrWhiteSpace(identityId)) return null;

        return await users.GetUserByIdentityIdAsync(identityId)
            ?? await users.LinkLegacyIdentityProfileAsync(identityId);
    }

    public async Task SetCultureAsync(string culture)
    {
        var user = await GetUserAsync();
        if (user is null) return;

        await using var db = await contextFactory.CreateDbContextAsync();
        await db.Users.Where(row => row.UserId == user.UserId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(row => row.Culture, culture));
    }
}
