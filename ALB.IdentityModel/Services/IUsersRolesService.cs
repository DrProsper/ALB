using ALB.CommonLibrary;
using ALB.IdentityModel.Data;
using Microsoft.AspNetCore.Identity;

namespace ALB.IdentityModel.Services;

public interface IUsersRolesService
{
    Task<ListData<IdentityRole>> GetRolesAsync(ListOptions options);
    Task<RoleInputModel?> GetRoleByNameAsync(string roleName);
    Task<RoleInputModel> GetRoleByIdAsync(string roleId);
    Task<ListData<ApplicationUser>> GetUsersAsync(string? roleId, ListOptions options);
    Task<UsersRolesResult> DeleteRoleAsync(string roleId);
    Task<UsersRolesResult> DeleteUserAsync(string userId);

    // UserManager / RoleManager related methods moved from UserEditor
    Task<IReadOnlyCollection<string>> GetAllRoleNamesAsync();
    Task<IReadOnlyCollection<string>> GetUserRolesAsync(string userId);
    Task<ApplicationUser?> FindUserByIdAsync(string userId);
    Task<IdentityResult> ChangePasswordAsync(string userId, string newPassword);
    Task<(IdentityResult Result, ApplicationUser? User)> CreateUserAsync(UserInputModel input);
    Task<IdentityResult> UpdateUserAsync(UserInputModel input);
}