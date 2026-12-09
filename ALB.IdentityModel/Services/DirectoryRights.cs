using System.Security.Claims;

namespace ALB.IdentityModel.Services;

public static class DirectoryRights
{
    public const string RootRole = "Root";
    public const string ClaimType = "ALB.Permission";
    public const string Edit = "Customers.Edit";
    public const string EditAddress = "Address.Edit";
    public const string Checked = "Customers.Checked";
    public const string ExportList = "Customers.ExportList";
    public const string ExportMailing = "Customers.ExportToXL";
    public const string ExportEvent = "Customers.Export";
    public const string ExportShark = "Customers.ExportToShark";
    public const string Review = "Customers.Review";
    public const string AssignSubscriptions = "Customers.AssignSubscriptions";
    public const string ViewProjects = "Projects.View";
    public const string ProjectHistory = "Projects.ViewHistory";
    public const string OtherProjects = "Projects.ViewOthers";
    public const string CreateProject = "Projects.Add";
    public static IReadOnlyList<string> ModuleRoles { get; } = Array.AsReadOnly(new[]
    {
        EditAddress, Edit, Checked, ExportList, ExportMailing, ExportEvent, ExportShark, Review, AssignSubscriptions,
        ViewProjects, ProjectHistory, OtherProjects, CreateProject
    });

    // Роли дают типовой набор прав, отдельное право также может прийти как claim пользователя.
    public static bool Allows(ClaimsPrincipal principal, string right) =>
        principal.Identity?.IsAuthenticated == true &&
        (principal.IsInRole(RootRole) || principal.IsInRole(right) || principal.HasClaim(ClaimType, right));
}
