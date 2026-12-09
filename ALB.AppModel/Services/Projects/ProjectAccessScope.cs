using ALB.AppModel.Services.Users;
using ALB.DataModel.ClientModels;
using ALB.IdentityModel.Services;
using ALB.Resources;
using System.Security.Claims;

namespace ALB.AppModel.Services.Projects;

internal sealed record ProjectAccessScope(Guid ActorId, bool ViewOthers, bool CanCreate, bool IsRoot)
{
    public static async Task<ProjectAccessScope> RequireAsync(ClaimsPrincipal principal, IAuthUser authUser, string right)
    {
        var allowed = right switch
        {
            DirectoryRights.ViewProjects => ProjectAccess.CanView(principal),
            DirectoryRights.ProjectHistory => ProjectAccess.CanViewHistory(principal),
            _ => DirectoryRights.Allows(principal, right)
        };
        if (!allowed) throw new ProjectOperationException(DirectoryResources.DirectoryAccessDenied);
        if (await authUser.GetUserAsync() is not { Active: true } user)
            throw new ProjectOperationException(AdminResources.UserProfileRequired);

        return new(user.UserId, DirectoryRights.Allows(principal, DirectoryRights.OtherProjects),
            DirectoryRights.Allows(principal, DirectoryRights.CreateProject), principal.IsInRole(DirectoryRights.RootRole));
    }

    public IQueryable<ProjectDraft> VisibleDrafts(IQueryable<ProjectDraft> query) =>
        query.Where(p => !p.IsDeleted && (ViewOthers || p.OwnerId == ActorId));

    public IQueryable<DirectoryBusinessReference> VisibleReferences(IQueryable<DirectoryBusinessReference> query) =>
        query.Where(p => p.Kind == DirectoryReferenceKind.Project && (ViewOthers || p.OwnerId == ActorId));

    // ViewOthers не даёт права правки; исключение для Root определено общим правилом Р01.
    public bool CanEditDraft(Guid ownerId) => CanCreate && (ownerId == ActorId || IsRoot);
}

public sealed class ProjectOperationException(string message) : InvalidOperationException(message);
