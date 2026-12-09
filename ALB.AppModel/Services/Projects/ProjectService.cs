using ALB.AppModel.Models.ClientModels;
using ALB.AppModel.Models.ProjectModels;
using ALB.AppModel.Services.Clients;
using ALB.AppModel.Services.Users;
using ALB.DataModel.ClientModels;
using ALB.DataModel.Data;
using ALB.DataModel.Enums;
using ALB.DataModel.Localization;
using ALB.DataModel.ProjectModels;
using ALB.IdentityModel.Services;
using ALB.Resources;
using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Services.Projects;

public sealed partial class ProjectService(IDbContextFactory<AlbDbContext> contextFactory, ClientDirectoryService directory,
    IAuthUser authUser)
{
    public async Task<ProjectPermissions> GetPermissionsAsync()
    {
        var principal = await directory.GetPrincipalAsync();
        return new(ProjectAccess.CanView(principal), DirectoryRights.Allows(principal, DirectoryRights.CreateProject),
            DirectoryRights.Allows(principal, DirectoryRights.OtherProjects));
    }

    public async Task<IReadOnlyList<ProjectHistoryRow>> GetHistoryAsync(Guid clientId, Guid? contactId,
        CancellationToken cancellationToken = default)
    {
        var scope = await RequireAccessAsync(DirectoryRights.ProjectHistory);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var family = await db.Clients.Where(c => c.Id == clientId)
            .Select(c => c.ParentId ?? c.Id).SingleAsync(cancellationToken);
        var projects = scope.VisibleProjects(db.Projects.AsNoTracking())
            .Where(p => (contactId == null || p.ContactId == contactId) &&
                (p.LegacyId == null ? p.ClientId == clientId :
                    db.Clients.Any(c => c.Id == p.ClientId && (c.Id == family || c.ParentId == family))));
        return await ProjectRows(projects)
            .OrderByDescending(p => p.Date.HasValue).ThenByDescending(p => p.Date).ThenBy(p => p.Id)
            .Select(p => new ProjectHistoryRow(p.Id, p.LegacyId, p.Number ?? p.Description ?? string.Empty,
                p.LegacyId.HasValue ? p.Description : p.Notes, p.Date, p.DraftCreatedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<ProjectParticipants> GetSelectionAsync(ClientContactSelection selection, LanguageId language,
        CancellationToken cancellationToken = default)
    {
        await RequireAccessAsync(DirectoryRights.CreateProject);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await ClientDirectoryService.RequireActiveProjectSelectionAsync(db, selection, cancellationToken);
        return await ReadParticipantsAsync(db, selection.ClientId, selection.ContactId, language, cancellationToken);
    }

    public Task<Guid> CreateDraftAsync(ClientContactSelection selection, string title, string? notes,
        CancellationToken cancellationToken = default) =>
        directory.StartProjectAsync(selection, title, notes, cancellationToken);

    public async Task<ProjectDraftCard?> GetDraftAsync(Guid id, LanguageId language, CancellationToken cancellationToken = default)
    {
        var scope = await RequireAccessAsync(DirectoryRights.ViewProjects);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var row = await scope.VisibleProjects(db.Projects.AsNoTracking())
            .Where(p => p.Id == id && p.LegacyId == null)
            .Select(p => new { p.Id, p.Title, p.Notes, p.ClientId, p.ContactId, p.OwnerId,
                Owner = p.Owner.UserName, p.CreateTime, p.Xmin })
            .SingleOrDefaultAsync(cancellationToken);
        if (row is null) return null;

        var participants = await ReadParticipantsAsync(db, row.ClientId, row.ContactId, language, cancellationToken);
        return new(row.Id, row.Title ?? string.Empty, row.Notes, participants, row.Owner, row.CreateTime, row.Xmin,
            scope.CanEditDraft(row.OwnerId));
    }

    public async Task UpdateDraftAsync(Guid id, uint version, string title, string? notes,
        CancellationToken cancellationToken = default)
    {
        var scope = await RequireAccessAsync(DirectoryRights.ViewProjects);
        if (!scope.CanCreate) throw new ProjectOperationException(DirectoryResources.DirectoryAccessDenied);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var draft = await scope.VisibleProjects(db.Projects)
            .SingleOrDefaultAsync(p => p.Id == id && p.LegacyId == null, cancellationToken);
        if (draft is null) throw new ProjectOperationException(ErrorMessagesResources.RecordNotFound);
        if (!scope.CanEditDraft(draft.OwnerId))
            throw new ProjectOperationException(DirectoryResources.DirectoryAccessDenied);
        if (draft.Xmin != version) throw new DbUpdateConcurrencyException();

        var name = ClientDirectoryService.RequireProjectTitle(title);
        var normalizedNotes = ClientDirectoryService.Clean(notes);
        if (draft.Title == name && draft.Notes == normalizedNotes) return;

        // Текущий xmin проверяется EF при UPDATE; проверка выше ловит изменения до загрузки контекста.
        draft.Title = name;
        draft.Notes = normalizedNotes;
        draft.ModifyTime = DateTime.UtcNow;
        ClientDirectoryService.AddAudit(db, scope.ActorId, id, TableId.Projects, DirectoryAuditAction.Edit);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<LegacyProjectCard?> GetLegacyAsync(int id, LanguageId language, CancellationToken cancellationToken = default)
    {
        var scope = await RequireAccessAsync(DirectoryRights.ViewProjects);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var row = await ProjectRows(scope.VisibleProjects(db.Projects.AsNoTracking()))
            .Where(p => p.LegacyId == id)
            .Select(p => new { p.Number, p.Description, p.ClientId, p.ContactId, p.Date,
                Owner = db.Users.Where(u => u.UserId == p.OwnerId).Select(u => u.UserName).FirstOrDefault() })
            .SingleOrDefaultAsync(cancellationToken);
        if (row is null) return null;

        var participants = await ReadParticipantsAsync(db, row.ClientId, row.ContactId, language, cancellationToken);
        return new(row.Number ?? string.Empty, row.Description, participants, row.Owner, row.Date);
    }

    private static IQueryable<ProjectListItem> ProjectRows(IQueryable<Project> projects) =>
        projects.Select(p => new ProjectListItem
        {
            Id = p.Id,
            LegacyId = p.LegacyId,
            ClientId = p.ClientId,
            ContactId = p.ContactId,
            OwnerId = p.OwnerId,
            Number = p.ProjectNumber.HasValue ? (p.Prefix ?? string.Empty).Trim() + p.ProjectNumber.Value.ToString() : null,
            Nickname = p.LegacyId.HasValue ? p.Title : null,
            Description = p.LegacyId.HasValue ? p.Instruments : p.Title,
            Status = p.Status,
            Notes = p.Notes,
            Date = p.LegacyId.HasValue ? p.ProjectDate : DateOnly.FromDateTime(p.CreateTime),
            DraftCreatedAt = p.LegacyId.HasValue ? null : p.CreateTime
        });

    private async Task<ProjectAccessScope> RequireAccessAsync(string right) =>
        await ProjectAccessScope.RequireAsync(await directory.GetPrincipalAsync(), authUser, right);

    private static async Task<ProjectParticipants> ReadParticipantsAsync(AlbDbContext db, Guid? clientId, Guid? contactId,
        LanguageId language, CancellationToken cancellationToken)
    {
        var organization = clientId is { } client
            ? await ClientDirectoryService.ClientRows(db.Clients.AsNoTracking().Where(c => c.Id == client), language)
                .Select(c => c.Name).SingleOrDefaultAsync(cancellationToken)
            : null;
        var contact = contactId is { } person
            ? await ClientDirectoryService.ContactRows(db.Contacts.AsNoTracking().Where(c => c.Id == person), language)
                .Select(c => c.Name).SingleOrDefaultAsync(cancellationToken)
            : null;
        return new(organization, contact);
    }

    private sealed class ProjectListItem
    {
        public Guid Id { get; init; }
        public int? LegacyId { get; init; }
        public Guid? ClientId { get; init; }
        public Guid? ContactId { get; init; }
        public Guid OwnerId { get; init; }
        public string? Number { get; init; }
        public string? Nickname { get; init; }
        public string? Description { get; init; }
        public ProjectStatus? Status { get; init; }
        public string? Notes { get; init; }
        public DateOnly? Date { get; init; }
        public DateTime? DraftCreatedAt { get; init; }
    }
}
