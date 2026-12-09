using ALB.AppModel.Models.ClientModels;
using ALB.AppModel.Services.Addresses;
using ALB.DataModel;
using ALB.DataModel.AddressModels;
using ALB.DataModel.Base;
using ALB.DataModel.ClientModels;
using ALB.DataModel.Data;
using ALB.DataModel.Enums;
using ALB.DataModel.Localization;
using ALB.IdentityModel.Services;
using ALB.Resources;
using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Services.Clients;

public sealed partial class ClientDirectoryService
{
    private const int DefaultLegacyClientId = 1;
    private const int ClientCodeLength = 4;
    private const string DirectoryWriteLock = nameof(ClientDirectoryService);
    internal static readonly LanguageId[] CardLanguages = [LanguageId.Russian, LanguageId.English, LanguageId.Ukrain];

    public async Task<ClientEditorData?> LoadClientAsync(Guid? id, LanguageId language)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var client = id is null ? new Client() : await db.Clients.AsNoTracking().Include(c => c.Translations)
            .Include(c => c.Address).ThenInclude(a => a!.Texts).SingleOrDefaultAsync(c => c.Id == id);
        if (client is null) return null;
        client.Address ??= new Address();
        foreach (var lang in CardLanguages)
        {
            if (client.Translations.All(t => t.LanguageId != lang))
                client.Translations.Add(new ClientTranslation { LanguageId = lang });
            if (client.Address.Texts.All(t => t.LanguageId != lang))
                client.Address.Texts.Add(new AddressText { LanguageId = lang });
        }

        var parentName = client.ParentId is { } parentId
            ? await ClientRows(db.Clients.AsNoTracking().Where(c => c.Id == parentId), language)
                .Select(c => c.Name).SingleOrDefaultAsync()
            : null;
        var documents = await GetDocumentStatusAsync(db, client.Id);
        var warning = id.HasValue ? await db.DirectoryBusinessReferences.Where(r => r.ClientId == client.Id &&
            r.Kind == DirectoryReferenceKind.ServiceCall && r.IsWarning).OrderByDescending(r => r.Date)
            .ThenByDescending(r => r.LegacyId).Select(r => r.Description ?? string.Empty).FirstOrDefaultAsync() : null;
        return new ClientEditorData(client, parentName, documents, warning);
    }

    public async Task<ContactEditorData?> LoadContactAsync(Guid? id, Guid? clientId, LanguageId language)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var contact = id is null ? new Contact() : await db.Contacts.AsNoTracking().Include(c => c.Translations)
            .SingleOrDefaultAsync(c => c.Id == id);
        if (contact is null) return null;

        if (id is null)
        {
            // В старом поиске новый контакт по умолчанию относился к организации с ключом 1.
            contact.ClientId = clientId ?? await db.Clients.AsNoTracking()
                .Where(c => c.ClientIdOld == DefaultLegacyClientId && !c.IsDeleted)
                .Select(c => c.Id).SingleOrDefaultAsync();
        }
        foreach (var lang in CardLanguages)
            if (contact.Translations.All(t => t.LanguageId != lang))
                contact.Translations.Add(new ContactTranslation { LanguageId = lang });

        var clientName = await ClientRows(db.Clients.AsNoTracking().Where(c => c.Id == contact.ClientId), language)
            .Select(c => c.Name).SingleOrDefaultAsync();
        return new ContactEditorData(contact, clientName);
    }

    public async Task<Guid> SaveClientAsync(Client draft)
    {
        var actor = await RequireActorAsync(DirectoryRights.Edit);
        if (string.IsNullOrWhiteSpace(draft.Translations.FirstOrDefault(t => t.LanguageId == LanguageId.Russian)?.Name))
            throw new InvalidOperationException(DirectoryResources.RussianNameRequired);
        var checkedRight = DirectoryRights.Allows(await GetPrincipalAsync(), DirectoryRights.Checked);
        var code = Clean(draft.Code)?.ToUpperInvariant();
        if (code is not null && (code.Length > ClientCodeLength || code.Any(c => c is < ' ' or > '~')))
            throw new InvalidOperationException(DirectoryResources.CodeFormat);

        await using var db = await contextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();
        await LockDirectoryAsync(db);
        var isNew = draft.Id == Guid.Empty;
        var client = isNew ? new Client { Id = Guid.NewGuid(), AuthorId = actor } :
            await db.Clients.Include(c => c.Translations).Include(c => c.Address).ThenInclude(a => a!.Texts)
                .SingleOrDefaultAsync(c => c.Id == draft.Id)
            ?? throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        if (!isNew && client.Xmin != draft.Xmin)
            throw new DbUpdateConcurrencyException();

        await ValidateParentAsync(db, client.Id, draft.ParentId);
        if (code != null && !string.Equals(client.Code, code, StringComparison.OrdinalIgnoreCase) &&
            await db.Clients.AnyAsync(c => c.Id != client.Id && c.Code != null && c.Code.ToUpper() == code))
            throw new InvalidOperationException(DirectoryResources.ClientCodeDuplicate);

        // Блокировку проверяем в сервисе, поскольку скрытое поле формы само по себе её не защищает.
        var protectedNameChanged = Changed(
            client.Translations.FirstOrDefault(t => t.LanguageId == LanguageId.Ukrain)?.Name,
            draft.Translations.FirstOrDefault(t => t.LanguageId == LanguageId.Ukrain)?.Name);
        var protectedAddressChanged = Changed(
            client.Address?.Texts.FirstOrDefault(t => t.LanguageId == LanguageId.Russian)?.Text,
            draft.Address?.Texts.FirstOrDefault(t => t.LanguageId == LanguageId.Russian)?.Text);
        if (!checkedRight && (client.IsBlocked != draft.IsBlocked || client.IsBlocked &&
            (protectedNameChanged || protectedAddressChanged || Changed(client.RegistrationNumber, draft.RegistrationNumber) ||
             Changed(client.VatNumber, draft.VatNumber) || Changed(client.TaxNumber, draft.TaxNumber))))
            throw new InvalidOperationException(DirectoryResources.CheckedFieldsLocked);
        if (draft.IsSanctionsChecked && !client.IsSanctionsChecked &&
            !await db.ClientDocuments.AnyAsync(d => d.ClientId == client.Id && !d.IsDeleted))
            throw new InvalidOperationException(DirectoryResources.MissingDocuments);

        await CheckLookupAsync(db, draft.ProfileId, DirectoryLookupKind.Profile);
        await CheckLookupAsync(db, draft.MinistryId, DirectoryLookupKind.Ministry);
        await CheckLookupAsync(db, draft.ApplicationGroupId, DirectoryLookupKind.ApplicationGroup);
        if (draft.Address is { } address)
        {
            await AddressAppService.ValidateAddressAsync(db, address);
            ApplyAddress(client, address);
        }

        var renamed = !isNew && draft.Translations.Any(t =>
            Changed(client.Translations.FirstOrDefault(n => n.LanguageId == t.LanguageId)?.Name, t.Name));
        client.ParentId = draft.ParentId;
        client.ProfileId = draft.ProfileId;
        client.MinistryId = draft.MinistryId;
        client.ApplicationGroupId = draft.ApplicationGroupId;
        client.Code = code;
        client.PreferredLanguageId = draft.PreferredLanguageId;
        client.UsePrimaryAddressAsLegal = draft.UsePrimaryAddressAsLegal;
        client.Phone = Clean(draft.Phone);
        client.AlternatePhone = Clean(draft.AlternatePhone);
        client.Fax = Clean(draft.Fax);
        client.AlternateFax = Clean(draft.AlternateFax);
        client.CountryPhoneCode = Clean(draft.CountryPhoneCode);
        client.AreaPhoneCode = Clean(draft.AreaPhoneCode);
        client.Email = Clean(draft.Email);
        client.Website = Clean(draft.Website);
        client.Notes = draft.Notes;
        client.RegistrationNumber = Clean(draft.RegistrationNumber);
        client.VatNumber = Clean(draft.VatNumber);
        client.TaxNumber = Clean(draft.TaxNumber);
        client.IsVip = draft.IsVip;
        client.IsBlacklisted = draft.IsBlacklisted;
        client.IsSupplier = draft.IsSupplier;
        client.IsDealer = draft.IsDealer;
        client.IsCompetitor = draft.IsCompetitor;
        client.HasCompetitorEquipment = draft.HasCompetitorEquipment;
        client.IsBlocked = draft.IsBlocked;
        client.IsIso17025 = draft.IsIso17025;
        client.IsSanctionsChecked = draft.IsSanctionsChecked;

        foreach (var input in draft.Translations)
        {
            var translation = client.Translations.FirstOrDefault(t => t.LanguageId == input.LanguageId);
            if (translation is null)
            {
                translation = new ClientTranslation { LanguageId = input.LanguageId };
                client.Translations.Add(translation);
            }
            translation.Name = Clean(input.Name);
            translation.ExtendedName = Clean(input.ExtendedName);
            translation.LegalAddress = input.LegalAddress;
        }

        if (isNew) db.Clients.Add(client);
        Touch(client, actor);
        AddAudit(db, actor, client.Id, TableId.Clients, isNew ? DirectoryAuditAction.Add : DirectoryAuditAction.Edit);
        if (renamed) await NotifySubscribersAsync(db, client.Id, DirectorySubscriptionKind.ClientRenamed);
        if (!client.IsSanctionsChecked) await EnsureReviewAsync(db, client.Id, actor);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return client.Id;
    }

    public async Task<Guid> SaveContactAsync(Contact draft, ContactLinksDraft? links = null)
    {
        var actor = await RequireActorAsync(DirectoryRights.Edit);
        foreach (var language in CardLanguages)
        {
            var name = draft.Translations.FirstOrDefault(t => t.LanguageId == language);
            if (string.IsNullOrWhiteSpace(name?.Salutation) || string.IsNullOrWhiteSpace(name.FirstName) ||
                string.IsNullOrWhiteSpace(name.LastName))
                throw new InvalidOperationException(string.Format(DirectoryResources.ContactNamesRequired, Languages.Name(language)));
        }

        await using var db = await contextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();
        await LockDirectoryAsync(db);
        if (!await db.Clients.AnyAsync(c => c.Id == draft.ClientId && !c.IsDeleted))
            throw new InvalidOperationException(DirectoryResources.ClientRequired);

        var isNew = draft.Id == Guid.Empty;
        var contact = isNew ? new Contact { Id = Guid.NewGuid(), AuthorId = actor } :
            await db.Contacts.Include(c => c.Translations).SingleOrDefaultAsync(c => c.Id == draft.Id)
            ?? throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        if (!isNew && contact.Xmin != draft.Xmin)
            throw new DbUpdateConcurrencyException();

        contact.ClientId = draft.ClientId;
        contact.PreferredLanguageId = draft.PreferredLanguageId;
        contact.PrintLanguageId = draft.PrintLanguageId;
        contact.Department = Clean(draft.Department);
        contact.Email = Clean(draft.Email);
        contact.Phone = Clean(draft.Phone);
        contact.AlternatePhone = Clean(draft.AlternatePhone);
        contact.MobilePhone = Clean(draft.MobilePhone);
        contact.AlternateMobilePhone = Clean(draft.AlternateMobilePhone);
        contact.HomePhone = Clean(draft.HomePhone);
        contact.Fax = Clean(draft.Fax);
        contact.AlternateFax = Clean(draft.AlternateFax);
        contact.BirthDate = draft.BirthDate;
        contact.Notes = draft.Notes;
        contact.Skype = Clean(draft.Skype);
        contact.Icq = Clean(draft.Icq);
        contact.IsBlacklisted = draft.IsBlacklisted;

        foreach (var input in draft.Translations)
        {
            var name = contact.Translations.FirstOrDefault(t => t.LanguageId == input.LanguageId);
            if (name is null)
            {
                name = new ContactTranslation { LanguageId = input.LanguageId };
                contact.Translations.Add(name);
            }
            name.Salutation = Clean(input.Salutation);
            name.FirstName = Clean(input.FirstName);
            name.MiddleName = Clean(input.MiddleName);
            name.LastName = Clean(input.LastName);
            name.JobTitle = Clean(input.JobTitle);
        }

        if (isNew) db.Contacts.Add(contact);
        if (links is { Changed: true }) await ApplyContactLinksAsync(db, contact, links, actor);
        Touch(contact, actor);
        AddAudit(db, actor, contact.Id, TableId.Contacts, isNew ? DirectoryAuditAction.Add : DirectoryAuditAction.Edit);
        await NotifySubscribersAsync(db, contact.ClientId, DirectorySubscriptionKind.ContactChanged, contact.Id);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return contact.Id;
    }

    public async Task SetClientDeletedAsync(Guid clientId, bool deleted)
    {
        var actor = await RequireActorAsync(DirectoryRights.Edit);
        await using var db = await contextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();
        await LockDirectoryAsync(db);
        var client = await db.Clients.FindAsync(clientId)
            ?? throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        if (client.IsDeleted == deleted) return;
        if (deleted && (await db.DirectoryBusinessReferences.AnyAsync(r => r.ClientId == clientId &&
            (r.Kind == DirectoryReferenceKind.Installation || r.Kind == DirectoryReferenceKind.HistoricalInstallation)
            || r.ContactId != null && db.Contacts.Any(c => c.Id == r.ContactId && c.ClientId == clientId) && r.Kind == DirectoryReferenceKind.Installation) ||
            await db.Projects.AnyAsync(p => !p.IsDeleted && p.ClientId == clientId)))
            throw new InvalidOperationException(DirectoryResources.ReferencedInDocuments);
        // Связанные контакты скрываются вместе с организацией, сохраняя собственную пометку.
        client.IsDeleted = deleted;
        Touch(client, actor);
        AddAudit(db, actor, clientId, TableId.Clients, deleted ? DirectoryAuditAction.Delete : DirectoryAuditAction.Restore);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    public async Task SetContactDeletedAsync(Guid contactId, bool deleted)
    {
        var actor = await RequireActorAsync(DirectoryRights.Edit);
        await using var db = await contextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();
        await LockDirectoryAsync(db);
        var contact = await db.Contacts.Include(c => c.Client).SingleOrDefaultAsync(c => c.Id == contactId)
            ?? throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        if (contact.IsDeleted == deleted) return;
        if (deleted && (await db.DirectoryBusinessReferences.AnyAsync(r => r.ContactId == contactId &&
            r.Kind != DirectoryReferenceKind.Contract && r.Kind != DirectoryReferenceKind.Project)
            || await db.Projects.AnyAsync(p => !p.IsDeleted && p.ContactId == contactId)))
            throw new InvalidOperationException(DirectoryResources.ReferencedInDocuments);
        if (!deleted && contact.Client.IsDeleted)
            throw new InvalidOperationException(DirectoryResources.ClientRequired);

        contact.IsDeleted = deleted;
        Touch(contact, actor);
        AddAudit(db, actor, contactId, TableId.Contacts, deleted ? DirectoryAuditAction.Delete : DirectoryAuditAction.Restore);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    public async Task SetParentAsync(Guid clientId, Guid parentId)
    {
        var actor = await RequireActorAsync(DirectoryRights.Edit);
        await using var db = await contextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();
        await LockDirectoryAsync(db);
        var client = await db.Clients.FindAsync(clientId)
            ?? throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        await ValidateParentAsync(db, clientId, parentId);
        client.ParentId = parentId;
        Touch(client, actor);
        AddAudit(db, actor, clientId, TableId.Clients, DirectoryAuditAction.Edit);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private static async Task ValidateParentAsync(AlbDbContext db, Guid id, Guid? parentId)
    {
        // Один и тот же обход нужен карточке и команде Copy as parent / Set as child.
        var seen = new HashSet<Guid> { id };
        while (parentId is { } value)
        {
            if (!seen.Add(value))
                throw new InvalidOperationException(DirectoryResources.ParentCycle);
            var parent = await db.Clients.AsNoTracking().Where(c => c.Id == value && !c.IsDeleted)
                .Select(c => new { c.ParentId }).SingleOrDefaultAsync();
            if (parent is null)
                throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
            parentId = parent.ParentId;
        }
    }

    private static async Task CheckLookupAsync(AlbDbContext db, Guid? id, DirectoryLookupKind kind)
    {
        if (id is not null && !await db.DirectoryLookups.AnyAsync(o => o.Id == id && o.Kind == kind))
            throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
    }

    private static void ApplyAddress(Client client, Address input)
    {
        var address = client.Address ??= new Address();
        address.CountryId = input.CountryId;
        address.RegionId = input.RegionId;
        address.CityId = input.CityId;
        address.StreetId = input.StreetId;
        address.House = input.House.Trim();
        address.ZipCode = input.ZipCode.Trim();
        address.AddInfo = input.AddInfo.Trim();
        address.PrimaryLanguageId = input.PrimaryLanguageId;
        foreach (var text in input.Texts)
        {
            var row = address.Texts.FirstOrDefault(x => x.LanguageId == text.LanguageId);
            if (row is null)
            {
                row = new AddressText { LanguageId = text.LanguageId };
                address.Texts.Add(row);
            }
            row.Text = text.Text;
        }
    }

    internal static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static bool Changed(string? first, string? second) => !string.Equals(Clean(first), Clean(second), StringComparison.Ordinal);
    private static Task<int> LockDirectoryAsync(AlbDbContext db, CancellationToken cancellationToken = default) =>
        db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtext({DirectoryWriteLock}))", cancellationToken);

    private static void Touch(BaseDbObject obj, Guid actor)
    {
        obj.OwnerId = actor;
        obj.ModifyTime = DateTime.UtcNow;
    }

    internal static void AddAudit(AlbDbContext db, Guid actor, Guid id, TableId table, DirectoryAuditAction action, string? details = null) =>
        db.DirectoryAuditEntries.Add(new DirectoryAuditEntry
        {
            ActorId = actor, EntityId = id, Table = table, Action = action, At = DateTime.UtcNow, Details = details
        });
}
