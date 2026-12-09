using ALB.CommonLibrary;
using ALB.CommonLibrary.Extensions;
using ALB.IdentityModel.Data;
using ALB.Resources;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ALB.IdentityModel.Services;

public class UsersRolesService(
    IDbContextFactory<MyIdentityDbContext> dbContextFactory,
    IServiceScopeFactory scopeFactory) : IUsersRolesService
{
    public async Task<ListData<IdentityRole>> GetRolesAsync(ListOptions options, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var data = db.Roles.WhereLikeAny(options.SearchColumns, options.SearchString);
        var items = await data.OrderBy(role => role.Name).GetPage(options, role => role.Id)
            .AsNoTracking().ToListAsync(cancellationToken);
        var total = await data.CountAsync(cancellationToken);
        return new ListData<IdentityRole> { Items = items, TotalItems = total };
    }

    public async Task<RoleInputModel?> GetRoleByNameAsync(string roleName)
    {
        if (string.IsNullOrWhiteSpace(roleName)) return null;

        await using var scope = scopeFactory.CreateAsyncScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var role = await roles.FindByNameAsync(roleName);
        return role is null ? null : new RoleInputModel { Id = role.Id, RoleName = role.Name };
    }

    public async Task<RoleInputModel> GetRoleByIdAsync(string? roleId)
    {
        if (string.IsNullOrWhiteSpace(roleId)) return new RoleInputModel();

        await using var db = await dbContextFactory.CreateDbContextAsync();
        return await db.Roles.Where(role => role.Id == roleId)
            .Select(role => new RoleInputModel { Id = role.Id, RoleName = role.Name })
            .SingleOrDefaultAsync() ?? new RoleInputModel();
    }

    public async Task<IdentityResult> SaveRoleAsync(string? roleId, string name, string requiredRoleName)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        if (roleId is null) return await roles.CreateAsync(new IdentityRole(name));

        var role = await roles.FindByIdAsync(roleId);
        if (role is null) return Failure(ErrorMessagesResources.RecordNotFound);
        if (role.Name == name) return IdentityResult.Success;
        // Имя встроенной роли используется атрибутом авторизации страницы Admin.
        if (IsRequiredRole(role, requiredRoleName)) return Failure(AdminResources.BuiltInRole);

        role.Name = name;
        return await roles.UpdateAsync(role);
    }

    public async Task<UsersRolesResult> DeleteRoleAsync(string roleId, string requiredRoleName)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        var role = await roles.FindByIdAsync(roleId);
        if (role is null) return UsersRolesResult.Failed([ErrorMessagesResources.RecordNotFound]);
        if (IsRequiredRole(role, requiredRoleName)) return UsersRolesResult.Failed([AdminResources.BuiltInRole]);
        if (await db.UserRoles.AnyAsync(relation => relation.RoleId == roleId))
            return UsersRolesResult.Failed([AdminResources.RoleInUse]);

        var result = await roles.DeleteAsync(role);
        return ToUsersRolesResult(result);
    }

    public async Task<ListData<ApplicationUser>> GetUsersAsync(string? roleId, ListOptions options,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var data = roleId is null
            ? db.Users
            : db.Users.Where(user => user.Roles.Any(role => role.RoleId == roleId));

        if (options.HideDeleted) data = data.Where(user => !user.IsDeleted);

        data = data.WhereLikeAny(options.SearchColumns, options.SearchString);
        // Порядок нужен даже при сброшенной сортировке, поскольку виртуальный список читает диапазоны строк.
        data = data.OrderBy(user => user.UserName).ThenBy(user => user.Id);
        var items = await data.GetPage(options).AsNoTracking().ToListAsync(cancellationToken);
        var total = await data.CountAsync(cancellationToken);
        return new ListData<ApplicationUser> { Items = items, TotalItems = total };
    }

    public async Task<UserInputModel> GetUserByIdAsync(string? userId)
    {
        var user = string.IsNullOrWhiteSpace(userId) ? null : await FindUserByIdAsync(userId);
        if (user is null) return new UserInputModel();

        return new UserInputModel
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Roles = (await GetUserRolesAsync(user.Id)).ToList()
        };
    }

    /// <summary>Изменяет доступ к аккаунту с сохранением идентификатора и связанных данных.</summary>
    public async Task<UsersRolesResult> SetUserDisabledAsync(string userId, bool disabled)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var manager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await manager.FindByIdAsync(userId);
        if (user is null) return UsersRolesResult.Failed([ErrorMessagesResources.RecordNotFound]);

        if (user.IsDeleted == disabled) return new UsersRolesResult().Success;

        user.IsDeleted = disabled;
        // Тот же Identity update сохраняет флаг и инвалидирует прежние сеансы при проверке stamp.
        var result = await manager.UpdateSecurityStampAsync(user);
        return ToUsersRolesResult(result);
    }

    public async Task<IReadOnlyCollection<string>> GetAllRoleNamesAsync()
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        return await db.Roles.Where(role => role.Name != null)
            .OrderBy(role => role.Name)
            .Select(role => role.Name!)
            .ToListAsync();
    }

    public async Task<IReadOnlyCollection<string>> GetUserRolesAsync(string userId)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        return await (from relation in db.UserRoles
                      where relation.UserId == userId
                      join role in db.Roles on relation.RoleId equals role.Id
                      where role.Name != null
                      select role.Name!).ToListAsync();
    }

    public async Task<ApplicationUser?> FindUserByIdAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId)) return null;

        await using var db = await dbContextFactory.CreateDbContextAsync();
        return await db.Users.AsNoTracking().SingleOrDefaultAsync(user => user.Id == userId);
    }

    public async Task<IdentityResult> ChangePasswordAsync(string userId, string newPassword)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var manager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await manager.FindByIdAsync(userId);
        if (user is null) return Failure(ErrorMessagesResources.RecordNotFound);

        // Reset проверяет новый пароль до записи и сохраняет старый, если валидация не прошла.
        var token = await manager.GeneratePasswordResetTokenAsync(user);
        return await manager.ResetPasswordAsync(user, token, newPassword);
    }

    public async Task<(IdentityResult Result, ApplicationUser? User)> CreateUserAsync(UserInputModel input)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var manager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        // Запись аккаунта и его ролей должна либо сохраниться вместе, либо откатиться целиком.
        await using var transaction = await db.Database.BeginTransactionAsync();

        var user = new ApplicationUser { UserName = input.UserName, Email = input.Email, PhoneNumber = input.PhoneNumber };
        var result = await manager.CreateAsync(user, input.Password);
        if (!result.Succeeded) return (result, null);

        result = await UpdateRolesAsync(manager, db, user, input.Roles);
        if (!result.Succeeded) return (result, null);

        await transaction.CommitAsync();
        return (IdentityResult.Success, user);
    }

    public async Task<IdentityResult> UpdateUserAsync(UserInputModel input)
    {
        if (input.Id is null) return Failure(ErrorMessagesResources.RecordNotFound);

        await using var scope = scopeFactory.CreateAsyncScope();
        var manager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var user = await manager.FindByIdAsync(input.Id);
        if (user is null) return Failure(ErrorMessagesResources.RecordNotFound);

        // Подтверждение почты относится к прежнему адресу, если его изменил администратор.
        if (user.Email != input.Email) user.EmailConfirmed = false;
        user.UserName = input.UserName;
        user.Email = input.Email;
        user.PhoneNumber = input.PhoneNumber;
        var result = await manager.UpdateAsync(user);
        if (!result.Succeeded) return result;

        result = await UpdateRolesAsync(manager, db, user, input.Roles);
        if (!result.Succeeded) return result;

        await transaction.CommitAsync();
        return IdentityResult.Success;
    }

    private static async Task<IdentityResult> UpdateRolesAsync(UserManager<ApplicationUser> manager,
        IdentityDbContext db, ApplicationUser user, IReadOnlyCollection<string> selectedRoles)
    {
        var roleComparer = StringComparer.OrdinalIgnoreCase;
        var currentRoles = await manager.GetRolesAsync(user);
        var toAdd = selectedRoles.Except(currentRoles, roleComparer).ToArray();
        var toRemove = currentRoles.Except(selectedRoles, roleComparer).ToArray();
        if (toAdd.Length == 0 && toRemove.Length == 0) return IdentityResult.Success;

        if (toAdd.Length > 0)
        {
            var available = await db.Roles.Select(role => role.Name).ToListAsync();
            if (toAdd.Except(available, roleComparer).Any()) return Failure(AdminResources.RolesChanged);

            var result = await manager.AddToRolesAsync(user, toAdd);
            if (!result.Succeeded) return result;
        }

        if (toRemove.Length > 0)
        {
            var result = await manager.RemoveFromRolesAsync(user, toRemove);
            if (!result.Succeeded) return result;
        }

        return await manager.UpdateSecurityStampAsync(user);
    }

    private static bool IsRequiredRole(IdentityRole role, string requiredRoleName) =>
        string.Equals(role.Name, requiredRoleName, StringComparison.OrdinalIgnoreCase);

    private static IdentityResult Failure(string description) => IdentityResult.Failed(
        new IdentityError { Description = description });

    private static UsersRolesResult ToUsersRolesResult(IdentityResult result) => result.Succeeded
        ? new UsersRolesResult().Success
        : UsersRolesResult.Failed(result.Errors.Select(error => error.Description).ToList());
}
