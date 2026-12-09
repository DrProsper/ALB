using ALB.AppModel.Models.ClientModels;
using ALB.DataModel;
using ALB.DataModel.ClientModels;
using ALB.DataModel.Data;
using ALB.DataModel.Enums;
using ALB.DataModel.Localization;
using ALB.IdentityModel.Data;
using ALB.IdentityModel.Services;
using ALB.Resources;
using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Services.Clients;

public sealed partial class ClientDirectoryService
{
    private const int RecentDdpDays = 30;
    private const int DocumentValidityDays = 365;

    private static async Task<DocumentStatus> GetDocumentStatusAsync(AlbDbContext db, Guid clientId)
    {
        var dates = await db.ClientDocuments.AsNoTracking().Where(d => d.ClientId == clientId && !d.IsDeleted)
            .Select(d => d.DocumentDate).ToListAsync();
        return new DocumentStatus(dates.Count, dates.Any(d => !d.HasValue),
            dates.Max() is { } latest && latest.AddYears(1) < DateOnly.FromDateTime(DateTime.Today));
    }

    public async Task<IReadOnlyList<ClientDocumentRow>> GetDocumentsAsync(Guid clientId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.ClientDocuments.AsNoTracking().Where(d => d.ClientId == clientId && !d.IsDeleted)
            .OrderByDescending(d => d.DocumentDate).ThenBy(d => d.Id)
            .Select(d => new ClientDocumentRow(d.Id, d.DocumentDate, d.FileName, d.Notes, d.Content != null))
            .ToListAsync();
    }

    public async Task<DirectoryFile?> GetDocumentAsync(Guid id, bool original = false)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var stored = await db.ClientDocuments.AsNoTracking().Where(d => d.Id == id && !d.IsDeleted && d.Content != null)
            .Select(d => new { d.LegacyId, File = new DirectoryFile(d.FileName, d.ContentType, d.Content!) }).SingleOrDefaultAsync();
        return stored is { LegacyId: not null } && !original ? LegacyDocumentFile.Unwrap(stored.File) : stored?.File;
    }

    public async Task SaveDocumentAsync(Guid clientId, Guid? id, DateOnly? date, string? notes, DirectoryFile? attachment)
    {
        var actor = await RequireActorAsync(DirectoryRights.Edit);
        if (attachment?.Content.Length > DocumentUploadLimit)
            throw new InvalidOperationException(string.Format(DirectoryResources.DocumentTooLarge, DocumentUploadLimit));
        await using var db = await contextFactory.CreateDbContextAsync();
        if (!await db.Clients.AnyAsync(c => c.Id == clientId && !c.IsDeleted))
            throw new InvalidOperationException(DirectoryResources.ClientRequired);

        var doc = id is null ? new ClientDocument { Id = Guid.NewGuid(), ClientId = clientId, AuthorId = actor } :
            await db.ClientDocuments.SingleOrDefaultAsync(d => d.Id == id && d.ClientId == clientId && !d.IsDeleted)
            ?? throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        doc.DocumentDate = date;
        doc.Notes = notes;
        if (attachment is not null)
        {
            doc.FileName = Path.GetFileName(attachment.Name);
            doc.ContentType = attachment.ContentType;
            doc.Content = attachment.Content;
        }
        Touch(doc, actor);
        if (id is null) db.ClientDocuments.Add(doc);
        AddAudit(db, actor, doc.Id, TableId.ClientDocs, id is null ? DirectoryAuditAction.Add : DirectoryAuditAction.Edit);
        await db.SaveChangesAsync();
    }

    public async Task RemoveDocumentAsync(Guid id)
    {
        var actor = await RequireActorAsync(DirectoryRights.Edit);
        await using var db = await contextFactory.CreateDbContextAsync();
        var doc = await db.ClientDocuments.FindAsync(id) ?? throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        doc.IsDeleted = true;
        Touch(doc, actor);
        AddAudit(db, actor, id, TableId.ClientDocs, DirectoryAuditAction.Delete);
        await db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<DirectoryEventRow>> GetEventsAsync(string? group = null, Guid? responsible = null)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.DirectoryEvents.AsNoTracking()
            .Where(e => !e.IsDeleted && (group == null || e.Group == group) && (responsible == null || e.ResponsibleId == responsible))
            .OrderByDescending(e => e.CreateTime).ThenByDescending(e => e.LegacyId).ThenBy(e => e.Id)
            .Select(e => new DirectoryEventRow(e.Id, e.Name, e.Group, e.ResponsibleId, e.IsComplete, e.CompletedOn,
                db.ContactEvents.Count(l => l.EventId == e.Id && !l.Contact.IsDeleted && !l.Contact.Client.IsDeleted)))
            .ToListAsync();
    }

    public async Task<IReadOnlyList<LookupOption>> GetStaffAsync()
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.Users.AsNoTracking().Where(u => u.Active)
            .OrderBy(u => u.UserName).Select(u => new LookupOption(u.UserId, u.UserName, null, null)).ToListAsync();
    }

    public async Task<Guid> SaveEventAsync(DirectoryEventRow draft)
    {
        var actor = await RequireActorAsync(DirectoryRights.Edit);
        if (string.IsNullOrWhiteSpace(draft.Name) || string.IsNullOrWhiteSpace(draft.Group))
            throw new InvalidOperationException(string.Format(ErrorMessagesResources.Required,
                $"{DirectoryResources.EventName}, {DirectoryResources.EventGroup}"));

        await using var db = await contextFactory.CreateDbContextAsync();
        var isNew = draft.Id == Guid.Empty;
        var item = isNew ? new DirectoryEvent { Id = Guid.NewGuid(), AuthorId = actor } :
            await db.DirectoryEvents.SingleOrDefaultAsync(e => e.Id == draft.Id && !e.IsDeleted)
            ?? throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        item.Name = draft.Name.Trim();
        item.Group = draft.Group.Trim();
        item.ResponsibleId = draft.ResponsibleId ?? actor;
        item.IsComplete = draft.IsComplete;
        item.CompletedOn = draft.IsComplete ? draft.CompletedOn ?? DateOnly.FromDateTime(DateTime.Today) : null;
        Touch(item, actor);
        if (isNew) db.DirectoryEvents.Add(item);
        AddAudit(db, actor, item.Id, TableId.Facts, isNew ? DirectoryAuditAction.Add : DirectoryAuditAction.Edit);
        await db.SaveChangesAsync();
        return item.Id;
    }

    public async Task RemoveEventAsync(Guid eventId)
    {
        var actor = await RequireActorAsync(DirectoryRights.Edit);
        await using var db = await contextFactory.CreateDbContextAsync();
        var item = await db.DirectoryEvents.FindAsync(eventId)
            ?? throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        item.IsDeleted = true;
        Touch(item, actor);
        AddAudit(db, actor, item.Id, TableId.Facts, DirectoryAuditAction.Delete);
        await db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<ContactEventRow>> GetContactEventsAsync(Guid contactId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.ContactEvents.AsNoTracking().Where(x => x.ContactId == contactId && !x.Event.IsDeleted)
            .OrderBy(x => x.Event.Name).Select(x => new ContactEventRow(x.EventId, x.Event.Name, x.IsComplete, x.IsPrinted)).ToListAsync();
    }

    public async Task AddEventContactsAsync(Guid eventId, IReadOnlyCollection<Guid> ids)
    {
        await RequireActorAsync(DirectoryRights.Edit);
        if (ids.Count == 0) return;
        await using var db = await contextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();
        await LockDirectoryAsync(db);
        if (!await db.DirectoryEvents.AnyAsync(e => e.Id == eventId && !e.IsDeleted))
            throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        var idsArray = ids.Distinct().ToArray();
        var valid = await db.Contacts.Where(c => idsArray.Contains(c.Id) && !c.IsDeleted && !c.Client.IsDeleted)
            .Select(c => c.Id).ToListAsync();
        if (valid.Count != idsArray.Length) throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        var existing = await db.ContactEvents.Where(e => e.EventId == eventId && idsArray.Contains(e.ContactId))
            .Select(e => e.ContactId).ToListAsync();
        db.ContactEvents.AddRange(valid.Except(existing).Select(id => new ContactEvent { EventId = eventId, ContactId = id }));
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    public async Task RemoveEventContactsAsync(Guid eventId, IReadOnlyCollection<Guid> ids)
    {
        await RequireActorAsync(DirectoryRights.Edit);
        var idsArray = ids.Distinct().ToArray();
        await using var db = await contextFactory.CreateDbContextAsync();
        await db.ContactEvents.Where(e => e.EventId == eventId && idsArray.Contains(e.ContactId)).ExecuteDeleteAsync();
    }

    public async Task SetEventContactStateAsync(Guid eventId, Guid contactId, bool? complete, bool? printed)
    {
        await RequireActorAsync(DirectoryRights.Edit);
        await using var db = await contextFactory.CreateDbContextAsync();
        var link = await db.ContactEvents.FindAsync(eventId, contactId)
            ?? throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        if (complete.HasValue) link.IsComplete = complete.Value;
        if (printed.HasValue) link.IsPrinted = printed.Value;
        await db.SaveChangesAsync();
    }

    public async Task SetParticipantLanguageAsync(Guid eventId, Guid contactId, LanguageId language)
    {
        var actor = await RequireActorAsync(DirectoryRights.Edit);
        if (!CardLanguages.Contains(language)) throw new ArgumentOutOfRangeException(nameof(language));
        await using var db = await contextFactory.CreateDbContextAsync();
        var contact = await db.Contacts.SingleOrDefaultAsync(c => c.Id == contactId && !c.IsDeleted && !c.Client.IsDeleted &&
            c.Events.Any(e => e.EventId == eventId && !e.Event.IsDeleted))
            ?? throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        // Язык печати хранится в карточке и должен меняться для всех событий этого контакта.
        contact.PrintLanguageId = language;
        Touch(contact, actor);
        AddAudit(db, actor, contactId, TableId.Contacts, DirectoryAuditAction.Edit);
        await db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<ParticipantRow>> GetParticipantsAsync(Guid eventId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var rows = await db.ContactEvents.AsNoTracking()
            .Where(e => e.EventId == eventId && !e.Event.IsDeleted && !e.Contact.IsDeleted && !e.Contact.Client.IsDeleted)
            .Include(e => e.Contact.Translations).Include(e => e.Contact.Client.Translations)
            .Include(e => e.Contact.Client.Address).ThenInclude(a => a!.Texts)
            .AsSplitQuery().ToListAsync();
        return rows.Select(row =>
        {
            var c = row.Contact;
            var language = c.PrintLanguageId ?? c.PreferredLanguageId;
            var translation = c.Translations.FirstOrDefault(t => t.LanguageId == language);
            var org = c.Client.Translations.FirstOrDefault(t => t.LanguageId == language);
            var address = c.Client.UsePrimaryAddressAsLegal
                ? c.Client.Address?.Texts.FirstOrDefault(t => t.LanguageId == language)?.Text
                : org?.LegalAddress;
            return new ParticipantRow(c.Id, c.ClientId, org?.Name ?? string.Empty,
                string.Join(" ", new[] { translation?.LastName, translation?.FirstName, translation?.MiddleName }
                    .Where(x => !string.IsNullOrWhiteSpace(x))), translation?.Salutation, translation?.FirstName,
                translation?.MiddleName, translation?.LastName, translation?.JobTitle, c.Email, c.Phone, c.Fax, address, language,
                row.IsComplete, row.IsPrinted, c.IsExported);
        }).OrderBy(x => x.Name).ThenBy(x => x.ContactId).ToArray();
    }

    public async Task MarkLabelsPrintedAsync(Guid eventId, IReadOnlyCollection<Guid> ids)
    {
        var actor = await RequireActorAsync(DirectoryRights.ExportEvent);
        var selected = ids.Distinct().ToArray();
        if (selected.Length == 0) return;
        await using var db = await contextFactory.CreateDbContextAsync();
        var links = await db.ContactEvents.Where(e => e.EventId == eventId && selected.Contains(e.ContactId)).ToListAsync();
        foreach (var link in links) link.IsPrinted = true;
        AddAudit(db, actor, eventId, TableId.Facts, DirectoryAuditAction.Print);
        await db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<EquipmentRow>> GetContactEquipmentAsync(Guid contactId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.ContactEquipment.AsNoTracking().Where(e => e.ContactId == contactId)
            .OrderBy(e => e.Equipment.Category).ThenBy(e => e.Equipment.Name)
            .Select(e => new EquipmentRow(e.Id, e.EquipmentId, e.Equipment.Name, e.Quantity, e.IsCompetitor)).ToListAsync();
    }

    public async Task<IReadOnlyList<ClientCompetitorCell>> GetCompetitorCellsAsync(Guid clientId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.ClientCompetitorCells.AsNoTracking().Where(e => e.ClientId == clientId).ToListAsync();
    }

    public async Task SaveCompetitorCellsAsync(Guid clientId, IReadOnlyCollection<ClientCompetitorCell> input, IReadOnlySet<MatrixValue> original)
    {
        var actor = await RequireActorAsync(DirectoryRights.Edit);
        await using var db = await contextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();
        await LockDirectoryAsync(db);
        if (!await db.Clients.AnyAsync(c => c.Id == clientId && !c.IsDeleted))
            throw new InvalidOperationException(DirectoryResources.ClientRequired);
        var current = await db.ClientCompetitorCells.Where(c => c.ClientId == clientId).ToListAsync();
        // Итоги вычисляются из всех вкладок, поэтому для сохранения сравниваем исходный состав всей матрицы.
        if (!original.SetEquals(current.Select(MatrixValue.From))) throw new DbUpdateConcurrencyException();
        foreach (var supplied in input)
        {
            var cell = current.Find(c => (c.Tab, c.Row, c.Column) == (supplied.Tab, supplied.Row, supplied.Column));
            if (supplied.Quantity is null && string.IsNullOrWhiteSpace(supplied.Text))
            {
                if (cell is not null) db.ClientCompetitorCells.Remove(cell);
                continue;
            }

            if (cell is null)
            {
                cell = new ClientCompetitorCell
                {
                    ClientId = clientId, Tab = supplied.Tab, Row = supplied.Row, Column = supplied.Column
                };
                db.ClientCompetitorCells.Add(cell);
            }
            cell.Quantity = supplied.Quantity;
            cell.Text = Clean(supplied.Text);
        }
        AddAudit(db, actor, clientId, TableId.Clients, DirectoryAuditAction.Edit);
        await NotifySubscribersAsync(db, clientId, DirectorySubscriptionKind.CompetitorEquipmentChanged);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    public async Task<IReadOnlyList<SubscriptionRow>> GetSubscriptionsAsync(Guid clientId)
    {
        var principal = await GetPrincipalAsync();
        var mayAssign = principal.IsInRole(AppOptions.AdminRole) || DirectoryRights.Allows(principal, DirectoryRights.AssignSubscriptions);
        var current = (await authUser.GetUserAsync())?.UserId;
        await using var db = await contextFactory.CreateDbContextAsync();
        return await (from s in db.ClientSubscriptions.AsNoTracking()
                      join user in db.Users on s.RecipientId equals user.UserId
                      where s.ClientId == clientId && (mayAssign || s.RecipientId == current)
                      orderby user.UserName, s.Kind
                      select new SubscriptionRow(s.Id, s.RecipientId, user.UserName, s.Kind)).ToListAsync();
    }

    public async Task SaveSubscriptionAsync(Guid clientId, Guid? id, Guid recipientId, DirectorySubscriptionKind kind)
    {
        var actor = await RequireActorAsync(DirectoryRights.Edit);
        var principal = await GetPrincipalAsync();
        var mayAssign = principal.IsInRole(AppOptions.AdminRole) || DirectoryRights.Allows(principal, DirectoryRights.AssignSubscriptions);
        if (recipientId != actor && !mayAssign)
            throw new InvalidOperationException(DirectoryResources.DirectoryAccessDenied);
        if (!Enum.IsDefined(kind)) throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        await using var db = await contextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();
        await LockDirectoryAsync(db);
        if (!await db.Users.AnyAsync(u => u.UserId == recipientId && u.Active) ||
            !await db.Clients.AnyAsync(c => c.Id == clientId && !c.IsDeleted))
            throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        if (await db.ClientSubscriptions.AnyAsync(s => s.ClientId == clientId && s.Id != id && s.RecipientId == recipientId && s.Kind == kind))
            throw new InvalidOperationException(DirectoryResources.AlreadySubscribed);
        var row = id is null ? new ClientSubscription { ClientId = clientId } :
            await db.ClientSubscriptions.SingleOrDefaultAsync(s => s.Id == id && s.ClientId == clientId &&
                (mayAssign || s.RecipientId == actor)) ?? throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        row.RecipientId = recipientId;
        row.Kind = kind;
        if (id is null) db.ClientSubscriptions.Add(row);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    public async Task RemoveSubscriptionAsync(Guid id)
    {
        var actor = await RequireActorAsync(DirectoryRights.Edit);
        var principal = await GetPrincipalAsync();
        var mayAssign = principal.IsInRole(AppOptions.AdminRole) || DirectoryRights.Allows(principal, DirectoryRights.AssignSubscriptions);
        await using var db = await contextFactory.CreateDbContextAsync();
        await db.ClientSubscriptions.Where(s => s.Id == id && (mayAssign || s.RecipientId == actor)).ExecuteDeleteAsync();
    }

    private static async Task NotifySubscribersAsync(AlbDbContext db, Guid clientId, DirectorySubscriptionKind kind,
        Guid? subjectId = null, CancellationToken cancellationToken = default)
    {
        var recipients = await (from subscription in db.ClientSubscriptions
                                join user in db.Users on subscription.RecipientId equals user.UserId
                                where subscription.ClientId == clientId && subscription.Kind == kind && user.Active
                                select user.UserId).Distinct().ToListAsync(cancellationToken);
        var subject = subjectId ?? clientId;
        var open = await db.DirectoryNotifications.Where(n => n.ClientId == clientId && n.SubjectId == subject && n.Kind == kind && n.ClosedAt == null)
            .ToDictionaryAsync(n => n.RecipientId, cancellationToken);
        foreach (var recipient in recipients)
        {
            if (open.TryGetValue(recipient, out var item))
                item.RaisedAt = DateTime.UtcNow;
            else
                db.DirectoryNotifications.Add(new DirectoryNotification
                    { ClientId = clientId, SubjectId = subject, RecipientId = recipient, Kind = kind, RaisedAt = DateTime.UtcNow });
        }
    }

    public async Task<IReadOnlyList<DirectoryNotificationRow>> GetNotificationsAsync(LanguageId language)
    {
        var recipient = (await authUser.GetUserAsync())?.UserId;
        if (recipient is null) return [];
        await using var db = await contextFactory.CreateDbContextAsync();
        var clients = ClientRows(db.Clients.AsNoTracking().Where(c => !c.IsDeleted), language);
        var notifications = await (from item in db.DirectoryNotifications.AsNoTracking()
                                   join client in clients on item.ClientId equals client.Id
                                   where item.RecipientId == recipient && item.ClosedAt == null
                                   select new DirectoryNotificationRow(item.Id, item.ClientId, client.Name, item.Kind, item.RaisedAt, item.SubjectId))
            .ToListAsync();
        // Задание проверки остаётся в списке до завершения заявки или отзыва права получателя.
        var assignments = await (from assignment in db.ClientReviewAssignments.AsNoTracking()
                                 join review in db.ClientReviews on assignment.ReviewId equals review.Id
                                 join client in clients on review.ClientId equals client.Id
                                 where assignment.RecipientId == recipient && assignment.ClosedAt == null && review.CompletedAt == null
                                 select new DirectoryNotificationRow(assignment.Id, review.ClientId, client.Name, null, assignment.AssignedAt, review.ClientId))
            .ToListAsync();
        return notifications.Concat(assignments).OrderByDescending(item => item.RaisedAt).ToArray();
    }

    public async Task CloseNotificationAsync(Guid id)
    {
        var recipient = (await authUser.GetUserAsync())?.UserId;
        if (recipient is null) return;
        await using var db = await contextFactory.CreateDbContextAsync();
        await db.DirectoryNotifications.Where(n => n.Id == id && n.RecipientId == recipient && n.ClosedAt == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(n => n.ClosedAt, DateTime.UtcNow));
    }

    public async Task<IReadOnlyList<ClientReviewRow>> GetReviewsAsync(LanguageId language)
    {
        await RequireActorAsync(DirectoryRights.Review);
        await using var db = await contextFactory.CreateDbContextAsync();
        var query = from review in db.ClientReviews.AsNoTracking()
                    join client in ClientRows(db.Clients.AsNoTracking(), language) on review.ClientId equals client.Id
                    where review.CompletedAt == null
                    orderby review.RequestedAt
                    select new ClientReviewRow(review.Id, review.ClientId, client.Name, review.RequestedAt,
                        db.ClientReviewAssignments.Count(a => a.ReviewId == review.Id && a.ClosedAt == null));
        return await query.ToListAsync();
    }

    public async Task RequestReviewAsync(Guid clientId)
    {
        var actor = await RequireActorAsync(DirectoryRights.Edit);
        await using var db = await contextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();
        await LockDirectoryAsync(db);
        if (!await db.Clients.AnyAsync(c => c.Id == clientId && !c.IsDeleted))
            throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        await EnsureReviewAsync(db, clientId, actor);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    public async Task ReviewSelectionAsync(Guid clientId)
    {
        // Выбор в вызывающий модуль ставит непроверенную организацию в общую очередь, даже при доступе на чтение.
        var actor = (await authUser.GetUserAsync())?.UserId ?? throw new InvalidOperationException(AdminResources.UserProfileRequired);
        await using var db = await contextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();
        await LockDirectoryAsync(db);
        if (await db.Clients.AnyAsync(c => c.Id == clientId && !c.IsDeleted && !c.IsSanctionsChecked))
        {
            await EnsureReviewAsync(db, clientId, actor);
            await db.SaveChangesAsync();
        }
        await transaction.CommitAsync();
    }

    public async Task CompleteReviewAsync(Guid reviewId, string result, bool sanctionsChecked)
    {
        var actor = await RequireActorAsync(DirectoryRights.Review);
        if (string.IsNullOrWhiteSpace(result))
            throw new InvalidOperationException(string.Format(ErrorMessagesResources.Required, DirectoryResources.ReviewResult));

        await using var db = await contextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();
        await LockDirectoryAsync(db);
        var review = await db.ClientReviews.SingleOrDefaultAsync(r => r.Id == reviewId && r.CompletedAt == null)
            ?? throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        var client = await db.Clients.FindAsync(review.ClientId)
            ?? throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        if (sanctionsChecked && !await db.ClientDocuments.AnyAsync(d => d.ClientId == client.Id && !d.IsDeleted))
            throw new InvalidOperationException(DirectoryResources.MissingDocuments);

        review.Result = result.Trim();
        review.CompletedAt = DateTime.UtcNow;
        review.CompletedById = actor;
        client.IsSanctionsChecked = sanctionsChecked;
        Touch(client, actor);
        var assignments = await db.ClientReviewAssignments.Where(x => x.ReviewId == review.Id && x.ClosedAt == null).ToListAsync();
        foreach (var assignment in assignments) assignment.ClosedAt = review.CompletedAt;
        AddAudit(db, actor, client.Id, TableId.Clients, DirectoryAuditAction.Edit);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private async Task EnsureReviewAsync(AlbDbContext db, Guid clientId, Guid actor)
    {
        var review = await db.ClientReviews.SingleOrDefaultAsync(r => r.ClientId == clientId && r.CompletedAt == null);
        if (review is null)
        {
            review = new ClientReview { Id = Guid.NewGuid(), ClientId = clientId, RequestedById = actor, RequestedAt = DateTime.UtcNow };
            db.ClientReviews.Add(review);
        }
        await ReconcileReviewAsync(db, review.Id, await GetReviewRecipientsAsync(db));
    }

    // Запускается также фоновым сверщиком при смене активных получателей.
    public async Task ReconcileOpenReviewsAsync(CancellationToken cancellationToken)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await LockDirectoryAsync(db);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var recent = today.AddDays(-RecentDdpDays);
        var validSince = today.AddDays(-DocumentValidityDays);
        var candidates = await db.DirectoryBusinessReferences
            .Where(s => s.Kind == DirectoryReferenceKind.LastDdpOffer && s.Date > recent && s.OwnerId != null &&
                db.Clients.Any(c => c.Id == s.ClientId && !c.IsDeleted) &&
                !db.ClientDocuments.Any(d => d.ClientId == s.ClientId && !d.IsDeleted && d.DocumentDate >= validSince) &&
                !db.ClientReviews.Any(r => r.ClientId == s.ClientId && (r.CompletedAt == null ||
                    DateOnly.FromDateTime(r.CompletedAt.Value) >= s.Date)))
            .Select(s => new { ClientId = s.ClientId!.Value, Actor = s.OwnerId!.Value }).ToListAsync(cancellationToken);
        var reviews = await db.ClientReviews.Where(r => r.CompletedAt == null).Select(r => r.Id).ToListAsync(cancellationToken);
        foreach (var candidate in candidates)
        {
            var review = new ClientReview { Id = Guid.NewGuid(), ClientId = candidate.ClientId,
                RequestedById = candidate.Actor, RequestedAt = DateTime.UtcNow };
            db.ClientReviews.Add(review);
            reviews.Add(review.Id);
        }
        if (reviews.Count == 0) return;
        var recipients = await GetReviewRecipientsAsync(db, cancellationToken);
        foreach (var review in reviews) await ReconcileReviewAsync(db, review, recipients, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<Guid>> GetReviewRecipientsAsync(AlbDbContext db, CancellationToken cancellationToken = default)
    {
        await using var identity = await identityFactory.CreateDbContextAsync(cancellationToken);
        var rightRole = DirectoryRights.Review.ToUpperInvariant();
        var rootRole = DirectoryRights.RootRole.ToUpperInvariant();
        var roleIds = identity.Roles.Where(r => r.NormalizedName == rightRole || r.NormalizedName == rootRole ||
            identity.RoleClaims.Any(c => c.RoleId == r.Id && c.ClaimType == DirectoryRights.ClaimType && c.ClaimValue == DirectoryRights.Review))
            .Select(r => r.Id);
        var accounts = await identity.Users.Where(u => !u.IsDeleted &&
            (u.Roles.Any(ur => roleIds.Contains(ur.RoleId)) ||
             identity.UserClaims.Any(c => c.UserId == u.Id && c.ClaimType == DirectoryRights.ClaimType && c.ClaimValue == DirectoryRights.Review)))
            .Select(u => u.Id).ToListAsync(cancellationToken);
        return await db.Users.Where(u => u.Active && u.IdentityUserId != null && accounts.Contains(u.IdentityUserId))
            .Select(u => u.UserId).ToListAsync(cancellationToken);
    }

    private static async Task ReconcileReviewAsync(AlbDbContext db, Guid reviewId, IReadOnlyList<Guid> recipients,
        CancellationToken cancellationToken = default)
    {
        var open = await db.ClientReviewAssignments.Where(a => a.ReviewId == reviewId && a.ClosedAt == null)
            .ToListAsync(cancellationToken);
        var now = DateTime.UtcNow;
        foreach (var assignment in open.Where(a => !recipients.Contains(a.RecipientId)))
            assignment.ClosedAt = now;
        db.ClientReviewAssignments.AddRange(recipients.Except(open.Select(a => a.RecipientId))
            .Select(id => new ClientReviewAssignment { ReviewId = reviewId, RecipientId = id, AssignedAt = now }));
    }
}
