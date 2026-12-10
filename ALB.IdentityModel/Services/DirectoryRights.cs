using ALB.CommonLibrary;
using System.Security.Claims;

namespace ALB.IdentityModel.Services;

public static class DirectoryRights
{
    public const string RootRole = "Root";
    public const string SuperuserRoles = AlbRoleNames.Administrator + "," + RootRole;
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
    public const string CheckPrice = "PriceList.CanCheck";
    public const string ManagePriceSuppliers = "PriceList.Suppliers";
    public static IReadOnlyList<string> ModuleRoles { get; } = Array.AsReadOnly(new[]
    {
        EditAddress, Edit, Checked, ExportList, ExportMailing, ExportEvent, ExportShark, Review, AssignSubscriptions,
        ViewProjects, ProjectHistory, OtherProjects, CreateProject, CheckPrice, ManagePriceSuppliers
    });

    // По Р01 роль Guru сама даёт полный доступ. Root сохраняется для ранее выданных назначений.
    public static bool IsSuperuser(ClaimsPrincipal principal) =>
        principal.Identity?.IsAuthenticated == true &&
        (principal.IsInRole(AlbRoleNames.Administrator) || principal.IsInRole(RootRole));

    public static bool Allows(ClaimsPrincipal principal, string right) =>
        IsSuperuser(principal) ||
        principal.Identity?.IsAuthenticated == true &&
        (principal.IsInRole(right) || principal.HasClaim(ClaimType, right));
}
