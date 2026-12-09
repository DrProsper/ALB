using ALB.DataModel.Services;
using ALB.IdentityModel.Data;
using ALB.IdentityModel.Services;
using Microsoft.AspNetCore.Identity;

namespace ALB.Services;

internal static class AdminBootstrap
{
    public const string SectionName = "AdminBootstrap";

    public static async Task InitializeAsync(IServiceProvider services, IConfigurationSection settings)
    {
        await using var scope = services.CreateAsyncScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        const string roleName = AppOptions.AdminRole;

        // Роли должны быть доступны для выбора в Admin. Назначает их администратор конкретным сотрудникам.
        foreach (var name in DirectoryRights.ModuleRoles.Prepend(roleName))
            if (!await roles.RoleExistsAsync(name))
            {
                var created = await roles.CreateAsync(new IdentityRole(name));
                if (!created.Succeeded && !await roles.RoleExistsAsync(name)) EnsureSucceeded(created);
            }

        var userName = settings[nameof(UserInputModel.UserName)] ?? AppOptions.AdminRole;
        var admin = await users.FindByNameAsync(userName);
        if (admin is null)
        {
            var password = settings[nameof(UserInputModel.Password)];
            if (string.IsNullOrEmpty(password)) return;

            var editor = scope.ServiceProvider.GetRequiredService<IUsersRolesService>();
            var (result, created) = await editor.CreateUserAsync(new UserInputModel
            {
                UserName = userName,
                Email = settings[nameof(UserInputModel.Email)],
                Password = password,
                Roles = [roleName]
            });
            EnsureSucceeded(result);
            admin = created;
        }

        // Существующий аккаунт не получает роль повторно, если доступ был отозван через Admin.
        if (admin is null || admin.IsDeleted || !await users.IsInRoleAsync(admin, roleName)) return;

        await scope.ServiceProvider.GetRequiredService<IUsersService>()
            .EnsureIdentityProfileAsync(admin.Id, admin.UserName!, admin.Email);
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(Environment.NewLine, result.Errors.Select(error => error.Description)));
    }
}
