using ALB.AppModel.Models.ClientModels;
using ALB.DataModel.ClientModels;
using ALB.DataModel.Enums;
using ALB.DataModel.Localization;
using ALB.IdentityModel.Services;
using ALB.Resources;
using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Services.Clients;

public sealed partial class ClientDirectoryService
{
    private const string FiredSalutation = "увол.";
    private const string DeceasedSalutation = "умер";

    public async Task<DirectoryFile> ExportClientsAsync(ClientFilter filter)
    {
        var actor = await RequireActorAsync(DirectoryRights.ExportList);
        await using var db = await contextFactory.CreateDbContextAsync();
        var rows = await ClientRows(ClientQuery(db, filter), filter.Language).OrderBy(row => row.Name).ThenBy(row => row.Id).ToListAsync();
        var file = DirectorySpreadsheet.Create(DirectoryResources.Clients,
            DirectoryResources.OrganizationExportColumns,
            rows.Select(row => new[] { row.Name, row.Address, row.Phone }), organizationList: true);
        AddAudit(db, actor, Guid.Empty, TableId.Clients, DirectoryAuditAction.Export, System.Text.Json.JsonSerializer.Serialize(filter));
        await db.SaveChangesAsync();
        return file;
    }

    public async Task<DirectoryFile> ExportContactsAsync(ContactFilter filter, bool mailing)
    {
        var actor = await RequireActorAsync(mailing ? DirectoryRights.ExportMailing : DirectoryRights.ExportList);
        await using var db = await contextFactory.CreateDbContextAsync();
        // Специальная рассылка ALBASE имеет собственный отбор по профилю, почте и региону.
        var scope = ContactQuery(db, mailing
            ? new ContactFilter { Language = LanguageId.Russian, ProfileId = filter.ProfileId, OnlyWithEmail = filter.OnlyWithEmail }
            : filter);
        string? profile = null;
        if (mailing)
        {
            if (filter.ProfileId is not { } profileId) throw new InvalidOperationException(DirectoryResources.SelectProfileForExport);
            profile = await db.DirectoryLookups.Where(x => x.Kind == DirectoryLookupKind.Profile && x.Id == profileId)
                .Select(x => x.Name).SingleOrDefaultAsync() ?? throw new InvalidOperationException(DirectoryResources.SelectProfileForExport);
            scope = scope.Where(c => c.Translations.Any(t => t.LanguageId == LanguageId.Russian &&
                t.Salutation != null && t.Salutation != FiredSalutation && t.Salutation != DeceasedSalutation));
            if (filter.OnlyWithEmail && filter.ExcludeRu)
                scope = scope.Where(c => !EF.Functions.ILike(c.Email!, RuEmailPattern) && c.Client.Address != null &&
                    c.Client.Address.Region != null && c.Client.Address.Region.RegionIdOld != ExcludedLegacyRegion);
        }

        var rows = await ContactRows(scope, mailing ? LanguageId.Russian : filter.Language)
            .OrderBy(row => row.Name).ThenBy(row => row.Id).ToListAsync();
        var file = DirectorySpreadsheet.Create(DirectoryResources.Contacts, DirectoryResources.ContactExportColumns,
            rows.Select(row => new[] { row.Name, row.JobTitle, row.Phone, mailing ? row.ClientFax : row.Fax, row.Email, row.ClientName, row.Address }), profile);
        AddAudit(db, actor, Guid.Empty, TableId.Contacts, DirectoryAuditAction.Export);
        await db.SaveChangesAsync();
        return file;
    }

    public async Task<DirectoryFile> ExportParticipantsAsync(Guid eventId, IReadOnlyCollection<Guid> selected, bool shark)
    {
        var actor = await RequireActorAsync(shark ? DirectoryRights.ExportShark : DirectoryRights.ExportEvent);
        if (selected.Count == 0) throw new InvalidOperationException(DirectoryResources.NoSelection);
        var keys = selected.ToHashSet();
        var rows = (await GetParticipantsAsync(eventId)).Where(row => keys.Contains(row.ContactId)).ToArray();
        if (rows.Length == 0) throw new InvalidOperationException(DirectoryResources.NoSelection);

        var file = DirectorySpreadsheet.Create(DirectoryResources.Participants, DirectoryResources.ContactExportColumns,
            rows.Select(row => new[] { row.Name, row.JobTitle, row.Phone, row.Fax, row.Email, row.ClientName, row.Address }));
        await using var db = await contextFactory.CreateDbContextAsync();
        AddAudit(db, actor, eventId, TableId.Facts, DirectoryAuditAction.Export, shark ? DirectoryRights.ExportShark : null);
        await db.SaveChangesAsync();
        return file;
    }

    public async Task MarkSharkExportedAsync(Guid eventId, IReadOnlyCollection<Guid> selected)
    {
        await RequireActorAsync(DirectoryRights.ExportShark);
        var keys = selected.ToArray();
        await using var db = await contextFactory.CreateDbContextAsync();
        await db.Contacts.Where(c => !c.IsDeleted && !c.Client.IsDeleted && keys.Contains(c.Id) &&
            db.ContactEvents.Any(e => e.EventId == eventId && !e.Event.IsDeleted && e.ContactId == c.Id))
            .ExecuteUpdateAsync(setters => setters.SetProperty(c => c.IsExported, true));
    }

}
