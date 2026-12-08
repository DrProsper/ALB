using ALB.CommonLibrary;
using ALB.CommonLibrary.Extensions;
using ALB.IdentityModel.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ALB.IdentityModel.Services;

public class UsersRolesService(
    IDbContextFactory<MyIdentityDbContext> dbContextFactory,
    UserManager<ApplicationUser> userManager) : IUsersRolesService
{
    #region Roles
    public async Task<ListData<IdentityRole>> GetRolesAsync(ListOptions options)
    {
        var db = await dbContextFactory.CreateDbContextAsync();
        IQueryable<IdentityRole> data = db.Roles;
        
        data = data.WhereLikeAny(options.SearchColumns, options.SearchString); 
        
        var items = await data.GetPage(options)
            .AsNoTracking()
            .ToListAsync();
        var total = await data.CountAsync();
        return new ListData<IdentityRole> { Items = items, TotalItems = total };
    }

    public async Task<RoleInputModel?> GetRoleByNameAsync(string roleName)
    {
        if (string.IsNullOrWhiteSpace(roleName)) return null;

        var db = await dbContextFactory.CreateDbContextAsync();
        var res = await db.Roles.Where(x => x.Name == roleName)
            .AsNoTracking()
            .FirstOrDefaultAsync();

        if (res is null) return null;
        var model = new RoleInputModel() { Id = res.Id, RoleName = res.Name };
        return model;
    }

    public async Task<RoleInputModel> GetRoleByIdAsync(string? roleId)
    {
        if (string.IsNullOrWhiteSpace(roleId)) return new RoleInputModel();

        var db = await dbContextFactory.CreateDbContextAsync();
        var res = await db.Roles.Where(x => x.Id == roleId)
            .AsNoTracking()
            .FirstOrDefaultAsync();
        if (res is null) return new RoleInputModel();

        var model = new RoleInputModel() { Id = res.Id, RoleName = res.Name };
        return model;
    }

    public async Task<UsersRolesResult> DeleteRoleAsync(string roleId)
    {
        if (string.IsNullOrWhiteSpace(roleId)) return UsersRolesResult.Failed(["Invalid role Id."]);

        var db = await dbContextFactory.CreateDbContextAsync();
        var res = await db.Roles.Where(x => x.Id == roleId).FirstOrDefaultAsync();
        if (res is null) return UsersRolesResult.Failed([$"Role {roleId} not found."]);

        var hasUsers = await db.Users.Where(x => x.Roles.Any(r => r.RoleId == roleId)).CountAsync();
        if (hasUsers > 0) return UsersRolesResult.Failed([$"The role {roleId} has users and cannot be deleted."]);

        db.Roles.Remove(res);
        await db.SaveChangesAsync();

        return new UsersRolesResult().Success;
    }
    #endregion

    #region Users
    public async Task<ListData<ApplicationUser>> GetUsersAsync(string? roleId, ListOptions options)
    {
        var db = await dbContextFactory.CreateDbContextAsync();

        var data = roleId is null
            ? db.Users : db.Users.Where(x => x.Roles.Any(r => r.RoleId == roleId));
        
        if (options.HideDeleted) data = data.Where(x => x.IsDeleted == false);
        
        data = data.WhereLikeAny(options.SearchColumns, options.SearchString);
        data = data.Order(options.SortColumn, options.SortDirection);

        var items = await data.GetPage(options)
            .AsNoTracking()
            .ToListAsync();
        var total = await data.CountAsync();
        var result = new ListData<ApplicationUser> { Items = items, TotalItems = total };
        return result;
    }
    
    public async Task<UserInputModel> GetUserByIdAsync(string? userId)
    {
        if (string.IsNullOrWhiteSpace(userId)) return new UserInputModel();

        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return new UserInputModel();

        var model = new UserInputModel()
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            Password = string.Empty,
            ConfirmPassword = string.Empty,
            PhoneNumber = user.PhoneNumber
        };

        // Populate roles from DB for the user
        var db = await dbContextFactory.CreateDbContextAsync();
        var roles = await (from ur in db.UserRoles
                           where ur.UserId == user.Id
                           join r in db.Roles on ur.RoleId equals r.Id
                           select r.Name).AsNoTracking().ToListAsync();
        model.Roles = roles.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();

        return model;
    }

    /// <summary>
    /// Отмечает флаг <see cref="ApplicationUser.IsDeleted"/> на противоположное значение.
    /// Пользователи из базы Identity не удаляются, т.к. это приведет к обрыву связей в основной базе.
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    public async Task<UsersRolesResult> DeleteUserAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId)) return UsersRolesResult.Failed(["Invalid role Id."]);

        var db = await dbContextFactory.CreateDbContextAsync();
        var user = await db.Users.Where(x => x.Id == userId).FirstOrDefaultAsync();
        if (user is null) return UsersRolesResult.Failed([$"User {userId} not found."]);
        
        // Вместо db.Users.Remove(user) изменяем флаг IdDeleted
        user.IsDeleted = !user.IsDeleted;

        await db.SaveChangesAsync();

        return new UsersRolesResult().Success;
    }
    #endregion

    #region UserManagerRoleManagerHelpers
    public async Task<IReadOnlyCollection<string>> GetAllRoleNamesAsync()
    {
        var db = await dbContextFactory.CreateDbContextAsync();
        return await db.Roles.AsNoTracking().Select(r => r.Name ?? string.Empty).ToListAsync() as IReadOnlyCollection<string>;
    }

    public async Task<IReadOnlyCollection<string>> GetUserRolesAsync(string userId)
    {
        var db = await dbContextFactory.CreateDbContextAsync();
        var roles = await (from ur in db.UserRoles
                           where ur.UserId == userId
                           join r in db.Roles on ur.RoleId equals r.Id
                           select r.Name).AsNoTracking().ToListAsync();
        return roles.Where(x => !string.IsNullOrWhiteSpace(x)).ToList() as IReadOnlyCollection<string>;
    }

    public async Task<ApplicationUser?> FindUserByIdAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId)) return null;
        return await userManager.FindByIdAsync(userId);
    }

    public async Task<IdentityResult> ChangePasswordAsync(string userId, string newPassword)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return IdentityResult.Failed(new IdentityError { Description = "User not found." });

        var removeRes = await userManager.RemovePasswordAsync(user);
        if (!removeRes.Succeeded) return removeRes;

        var addRes = await userManager.AddPasswordAsync(user, newPassword);
        return addRes;
    }

    public async Task<(IdentityResult Result, ApplicationUser? User)> CreateUserAsync(UserInputModel input)
    {
        var user = new ApplicationUser { UserName = input.UserName, Email = input.Email, PhoneNumber = input.PhoneNumber };
        var res = await userManager.CreateAsync(user, input.Password);
        if (!res.Succeeded) return (res, null);

        if (input.Roles != null && input.Roles.Any())
        {
            var res2 = await userManager.AddToRolesAsync(user, input.Roles);
            if (!res2.Succeeded) return (res2, user);
        }

        return (res, user);
    }

    public async Task<IdentityResult> UpdateUserAsync(UserInputModel input)
    {
        if (input.Id is null) return IdentityResult.Failed(new IdentityError { Description = "User Id is null." });
        var user = await userManager.FindByIdAsync(input.Id);
        if (user is null) return IdentityResult.Failed(new IdentityError { Description = "User not found." });

        user.UserName = input.UserName;
        user.Email = input.Email;
        user.PhoneNumber = input.PhoneNumber;

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded) return result;

        var allRoles = (await dbContextFactory.CreateDbContextAsync()).Roles.Select(r => r.Name ?? string.Empty).ToList();

        foreach (var role in allRoles)
        {
            if (input.Roles.Contains(role))
            {
                if (await userManager.IsInRoleAsync(user, role)) continue;
                var res2 = await userManager.AddToRoleAsync(user, role);
                if (!res2.Succeeded) return res2;
            }
            else
            {
                if (!await userManager.IsInRoleAsync(user, role)) continue;
                var res = await userManager.RemoveFromRoleAsync(user, role);
                if (!res.Succeeded) return res;
            }
        }

        return IdentityResult.Success;
    }
    #endregion
}