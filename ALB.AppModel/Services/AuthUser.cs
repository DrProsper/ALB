using ALB.DataModel.Data;
using ALB.DataModel.Users;

using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

using System.Security.Claims;

namespace ALB.AppModel.Services;

public class AuthUser : IAuthUser
{
    private readonly IDbContextFactory<AlbDbContext> dbContextFactory;

    public User User { get; set; } = new();

    public AuthUser(AuthenticationStateProvider authStateProvider,
        IConfiguration configuration,
        IDbContextFactory<AlbDbContext> contextFactory)
    {
        dbContextFactory = contextFactory;

        ClaimsPrincipal userState = authStateProvider.GetAuthenticationStateAsync().Result.User;
        if (!(userState.Identity?.IsAuthenticated ?? false))
        {
            return;
        }

        if (userState.Identity?.Name != null)
        {
            FillUserInfo(userState.Identity.Name);
        }
    }

    public async Task SetCultureAsync(string newculture)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();

        User? user = await db.Users.FirstOrDefaultAsync(x => x.UserId == User.UserId);
        if (user is null) return;
        user.Culture = newculture;
        await db.SaveChangesAsync();
    }

    private void FillUserInfo(string name)
    {
        using var db = dbContextFactory.CreateDbContext();

        var user = db.Users.FirstOrDefault(x => x.UserName == name);

        if (user != null && user.UserId != Guid.Empty) User = user;
    }
}
