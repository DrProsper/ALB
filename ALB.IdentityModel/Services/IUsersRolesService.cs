using ALB.CommonLibrary;
using ALB.IdentityModel.Data;
using Microsoft.AspNetCore.Identity;

namespace ALB.IdentityModel.Services;

public interface IUsersRolesService
{
    Task<ListData<IdentityRole>> GetRolesAsync(ListOptions options, CancellationToken cancellationToken = default);
    Task<RoleInputModel?> GetRoleByNameAsync(string roleName);
    Task<RoleInputModel> GetRoleByIdAsync(string? roleId);
    Task<IdentityResult> SaveRoleAsync(string? roleId, string name, string requiredRoleName);
    Task<ListData<ApplicationUser>> GetUsersAsync(string? roleId, ListOptions options,
        CancellationToken cancellationToken = default);
    Task<UserInputModel> GetUserByIdAsync(string? userId);
    Task<UsersRolesResult> DeleteRoleAsync(string roleId, string requiredRoleName);
    Task<UsersRolesResult> SetUserDisabledAsync(string userId, bool disabled);

    // UserManager / RoleManager related methods moved from UserEditor
    Task<IReadOnlyCollection<string>> GetAllRoleNamesAsync();
    Task<IReadOnlyCollection<string>> GetUserRolesAsync(string userId);
    Task<ApplicationUser?> FindUserByIdAsync(string userId);
    Task<IdentityResult> ChangePasswordAsync(string userId, string newPassword);
    Task<(IdentityResult Result, ApplicationUser? User)> CreateUserAsync(UserInputModel input);
    Task<IdentityResult> UpdateUserAsync(UserInputModel input);
}
