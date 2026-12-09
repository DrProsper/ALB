using ALB.DataModel;
using ALB.IdentityModel.Services;
using System.Security.Claims;

namespace ALB.AppModel.Services.Projects;

public static class ProjectAccess
{
    // Р01 даёт администратору базовый просмотр, но Р06 отдельно ограничивает охват чужих проектов.
    public static bool CanView(ClaimsPrincipal principal) =>
        DirectoryRights.Allows(principal, DirectoryRights.ViewProjects) ||
        principal.Identity?.IsAuthenticated == true && principal.IsInRole(AppOptions.AdminRole);

    public static bool CanViewHistory(ClaimsPrincipal principal) =>
        CanView(principal) && DirectoryRights.Allows(principal, DirectoryRights.ProjectHistory);
}
