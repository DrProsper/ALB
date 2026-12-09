using ALB.AppModel.Models.ClientModels;
using ALB.DataModel;
using ALB.DataModel.ClientModels;
using ALB.DataModel.Enums;
using ALB.IdentityModel.Services;
using ALB.Resources;
using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Services.Clients;

public sealed partial class ClientDirectoryService
{
    private const int ContractPlaceholder = 1;

    public async Task<IReadOnlyList<DirectoryBusinessReference>> GetReferencesAsync(Guid clientId, Guid? contactId, DirectoryReferenceKind kind)
    {
        var principal = await GetPrincipalAsync();
        if (principal.Identity?.IsAuthenticated != true) throw new InvalidOperationException(DirectoryResources.DirectoryAccessDenied);
        await using var db = await contextFactory.CreateDbContextAsync();
        var rows = db.DirectoryBusinessReferences.AsNoTracking().Where(r => r.Kind == kind);
        if (kind == DirectoryReferenceKind.Project)
        {
            var actor = await RequireActorAsync(DirectoryRights.ProjectHistory);
            if (!DirectoryRights.Allows(principal, DirectoryRights.OtherProjects)) rows = rows.Where(r => r.OwnerId == actor);
            var family = await db.Clients.Where(c => c.Id == clientId).Select(c => c.ParentId ?? c.Id).SingleAsync();
            rows = rows.Where(r => r.ClientId.HasValue && db.Clients.Any(c => c.Id == r.ClientId && (c.Id == family || c.ParentId == family)));
        }
        else
            rows = rows.Where(r => r.ClientId == clientId || kind == DirectoryReferenceKind.Contract && r.LegacyId == ContractPlaceholder);
        if (contactId.HasValue) rows = rows.Where(r => r.ContactId == contactId);
        return await rows.OrderByDescending(r => r.Date).ThenByDescending(r => r.LegacyId).ToListAsync();
    }

    public async Task<IReadOnlyList<ProjectDraft>> GetProjectDraftsAsync(Guid clientId, Guid? contactId)
    {
        var actor = await RequireActorAsync(DirectoryRights.ProjectHistory);
        var all = DirectoryRights.Allows(await GetPrincipalAsync(), DirectoryRights.OtherProjects);
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.ProjectDrafts.AsNoTracking().Where(p => p.ClientId == clientId && !p.IsDeleted &&
            (contactId == null || p.ContactId == contactId) && (p.OwnerId == actor || all)).OrderByDescending(p => p.CreateTime).ToListAsync();
    }

    public async Task<Guid> StartProjectAsync(ClientContactSelection selection, string title, string? notes)
    {
        var actor = await RequireActorAsync(DirectoryRights.CreateProject);
        if (string.IsNullOrWhiteSpace(title)) throw new InvalidOperationException(string.Format(ErrorMessagesResources.Required, DirectoryResources.Name));
        await using var db = await contextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();
        await LockDirectoryAsync(db);
        if (!await db.Clients.AnyAsync(c => c.Id == selection.ClientId && !c.IsDeleted) ||
            selection.ContactId.HasValue && !await db.Contacts.AnyAsync(c => c.Id == selection.ContactId && c.ClientId == selection.ClientId && !c.IsDeleted))
            throw new InvalidOperationException(DirectoryResources.ClientRequired);
        var draft = new ProjectDraft { Id = Guid.NewGuid(), ClientId = selection.ClientId, ContactId = selection.ContactId,
            AuthorId = actor, OwnerId = actor, Title = title.Trim(), Notes = Clean(notes) };
        db.ProjectDrafts.Add(draft);
        AddAudit(db, actor, draft.Id, TableId.Projects, DirectoryAuditAction.Add);
        await NotifySubscribersAsync(db, selection.ClientId, DirectorySubscriptionKind.NewProject, draft.Id);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return draft.Id;
    }

    public async Task<IReadOnlyList<CompetitorMatrixCaption>> GetMatrixCaptionsAsync()
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.CompetitorMatrixCaptions.AsNoTracking().ToListAsync();
    }

    public async Task SaveMatrixCaptionsAsync(IReadOnlyCollection<CompetitorMatrixCaption> captions)
    {
        var principal = await GetPrincipalAsync();
        if (!principal.IsInRole(AppOptions.AdminRole) && !principal.IsInRole(DirectoryRights.RootRole))
            throw new InvalidOperationException(DirectoryResources.DirectoryAccessDenied);
        await using var db = await contextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();
        await LockDirectoryAsync(db);
        foreach (var caption in captions)
        {
            if (string.IsNullOrWhiteSpace(caption.Caption)) throw new InvalidOperationException(string.Format(ErrorMessagesResources.Required, DirectoryResources.Name));
            var stored = await db.CompetitorMatrixCaptions.FindAsync(caption.Axis, caption.Position);
            if (stored is null) db.Add(new CompetitorMatrixCaption { Axis = caption.Axis, Position = caption.Position, Caption = caption.Caption.Trim() });
            else stored.Caption = caption.Caption.Trim();
        }
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
