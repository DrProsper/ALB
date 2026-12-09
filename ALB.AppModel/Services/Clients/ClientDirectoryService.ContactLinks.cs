using ALB.AppModel.Models.ClientModels;
using ALB.DataModel.ClientModels;
using ALB.DataModel.Data;
using ALB.Resources;
using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Services.Clients;

public sealed partial class ClientDirectoryService
{
    private static async Task ApplyContactLinksAsync(AlbDbContext db, Contact contact, ContactLinksDraft draft, Guid actor)
    {
        // Изменяем только отредактированные строки. Поздняя массовая отметка печати или новый участник не теряются.
        var events = await db.ContactEvents.Where(e => e.ContactId == contact.Id).ToDictionaryAsync(e => e.EventId);
        foreach (var original in draft.OriginalEvents)
        {
            var next = draft.Events.Find(e => e.EventId == original.EventId);
            if (next == original) continue;
            if (!events.TryGetValue(original.EventId, out var item) || item.IsComplete != original.Complete || item.IsPrinted != original.Printed)
                throw new DbUpdateConcurrencyException();
            if (next is null) db.Remove(item);
            else { item.IsComplete = next.Complete; item.IsPrinted = next.Printed; }
        }
        foreach (var next in draft.Events.Where(e => draft.OriginalEvents.All(o => o.EventId != e.EventId)))
        {
            if (events.ContainsKey(next.EventId)) throw new DbUpdateConcurrencyException();
            if (!await db.DirectoryEvents.AnyAsync(e => e.Id == next.EventId && !e.IsDeleted))
                throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
            db.ContactEvents.Add(new ContactEvent { ContactId = contact.Id, EventId = next.EventId, IsComplete = next.Complete, IsPrinted = next.Printed });
        }

        var equipment = await db.ContactEquipment.Where(e => e.ContactId == contact.Id).ToDictionaryAsync(e => e.Id);
        foreach (var original in draft.OriginalEquipment)
        {
            var next = draft.Equipment.Find(e => e.Id == original.Id);
            if (next == original) continue;
            if (!equipment.TryGetValue(original.Id, out var item) || item.EquipmentId != original.EquipmentId ||
                item.Quantity != original.Quantity || item.IsCompetitor != original.Competitor)
                throw new DbUpdateConcurrencyException();
            if (next is null) db.Remove(item);
        }

        foreach (var next in draft.Equipment.Except(draft.OriginalEquipment))
        {
            await CheckLookupAsync(db, next.EquipmentId, DirectoryLookupKind.Equipment);
            if (!equipment.TryGetValue(next.Id, out var item))
            {
                item = new ContactEquipment { Id = next.Id, ContactId = contact.Id };
                db.ContactEquipment.Add(item);
            }
            item.EquipmentId = next.EquipmentId;
            item.Quantity = next.Quantity;
            item.IsCompetitor = next.Competitor;
        }
        if (draft.Equipment.Except(draft.OriginalEquipment).Any(e => e.Competitor))
        {
            var client = await db.Clients.SingleAsync(c => c.Id == contact.ClientId);
            client.HasCompetitorEquipment = true;
            Touch(client, actor);
        }
    }
}
