using ALB.AppModel.Models.ClientModels;
using ALB.AppModel.Models.ProjectModels;
using ALB.AppModel.Services.Clients;
using ALB.AppModel.Services.Common;
using ALB.AppModel.Services.Users;
using ALB.CommonLibrary;
using ALB.DataModel.ClientModels;
using ALB.DataModel.Data;
using ALB.DataModel.Enums;
using ALB.DataModel.Localization;
using ALB.IdentityModel.Services;
using ALB.Resources;
using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Services.Projects;

public sealed class ProjectService(IDbContextFactory<AlbDbContext> contextFactory, ClientDirectoryService directory,
    IAuthUser authUser)
{
    public async Task<ProjectPermissions> GetPermissionsAsync()
    {
        var principal = await directory.GetPrincipalAsync();
        return new(ProjectAccess.CanView(principal), DirectoryRights.Allows(principal, DirectoryRights.CreateProject));
    }

    public async Task<ListData<ProjectListRow>> SearchAsync(string? search, LanguageId language, int offset, int limit,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(limit);
        var scope = await RequireAccessAsync(DirectoryRights.ViewProjects);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var drafts = scope.VisibleDrafts(db.ProjectDrafts.AsNoTracking());
        var history = scope.VisibleReferences(db.DirectoryBusinessReferences.AsNoTracking());
        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = DirectorySearch.ContainsPattern(search);
            drafts = drafts.Where(p => EF.Functions.ILike(p.Title, pattern, @"\"));
            history = history.Where(p => EF.Functions.ILike(p.Number, pattern, @"\") ||
                EF.Functions.ILike(p.Description!, pattern, @"\"));
        }

        // GUID черновика и ключ ALBASE различаются; объединяем только поля для списка, не сущности.
        var rows = drafts.Select(p => new ProjectListItem
            {
                DraftId = p.Id, LegacyId = null, Number = null, Description = p.Title, ClientId = p.ClientId,
                Date = DateOnly.FromDateTime(p.CreateTime)
            })
            .Concat(history.Select(p => new ProjectListItem
            {
                DraftId = null, LegacyId = p.LegacyId, Number = p.Number, Description = p.Description,
                ClientId = p.ClientId, Date = p.Date
            }));
        var total = await rows.CountAsync(cancellationToken);
        var clients = ClientDirectoryService.ClientRows(db.Clients.AsNoTracking(), language);
        var items = await rows.OrderByDescending(p => p.Date.HasValue).ThenByDescending(p => p.Date)
            .ThenByDescending(p => p.LegacyId).ThenBy(p => p.DraftId).Skip(offset).Take(limit)
            .Select(p => new ProjectListRow(p.DraftId, p.LegacyId, p.Number, p.Description,
                clients.Where(c => c.Id == p.ClientId).Select(c => c.Name).FirstOrDefault(), p.Date))
            .ToListAsync(cancellationToken);
        return new ListData<ProjectListRow> { Items = items, TotalItems = total };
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
        var row = await scope.VisibleDrafts(db.ProjectDrafts.AsNoTracking())
            .Where(p => p.Id == id)
            .Select(p => new { p.Id, p.Title, p.Notes, p.ClientId, p.ContactId, p.OwnerId,
                Owner = p.Owner.UserName, p.CreateTime, p.Xmin })
            .SingleOrDefaultAsync(cancellationToken);
        if (row is null) return null;

        var participants = await ReadParticipantsAsync(db, row.ClientId, row.ContactId, language, cancellationToken);
        return new(row.Id, row.Title, row.Notes, participants, row.Owner, row.CreateTime, row.Xmin, scope.CanEditDraft(row.OwnerId));
    }

    public async Task UpdateDraftAsync(Guid id, uint version, string title, string? notes,
        CancellationToken cancellationToken = default)
    {
        var scope = await RequireAccessAsync(DirectoryRights.ViewProjects);
        if (!scope.CanCreate) throw new ProjectOperationException(DirectoryResources.DirectoryAccessDenied);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var draft = await scope.VisibleDrafts(db.ProjectDrafts).SingleOrDefaultAsync(p => p.Id == id, cancellationToken);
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
        var row = await scope.VisibleReferences(db.DirectoryBusinessReferences.AsNoTracking())
            .Where(p => p.LegacyId == id)
            .Select(p => new { p.Number, p.Description, p.ClientId, p.ContactId, p.Date,
                Owner = db.Users.Where(u => u.UserId == p.OwnerId).Select(u => u.UserName).FirstOrDefault() })
            .SingleOrDefaultAsync(cancellationToken);
        if (row is null) return null;

        var participants = await ReadParticipantsAsync(db, row.ClientId, row.ContactId, language, cancellationToken);
        return new(row.Number, row.Description, participants, row.Owner, row.Date);
    }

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
        public Guid? DraftId { get; init; }
        public int? LegacyId { get; init; }
        public Guid? ClientId { get; init; }
        public string? Number { get; init; }
        public string? Description { get; init; }
        public DateOnly? Date { get; init; }
    }
}
