using ALB.IdentityModel.Services;
using System.Security.Claims;

namespace ALB.AppModel.Services.Projects;

public static class ProjectAccess
{
    public static bool CanView(ClaimsPrincipal principal) =>
        DirectoryRights.Allows(principal, DirectoryRights.ViewProjects);

    public static bool CanViewHistory(ClaimsPrincipal principal) =>
        CanView(principal) && DirectoryRights.Allows(principal, DirectoryRights.ProjectHistory);
}
