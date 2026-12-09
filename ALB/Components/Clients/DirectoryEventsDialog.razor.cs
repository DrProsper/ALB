using ALB.AppModel.Models.ClientModels;
using ALB.Resources;
using System.Text.Encodings.Web;

namespace ALB.Components.Clients;

public partial class DirectoryEventsDialog
{
    [Parameter] public Guid? ActiveEventId { get; set; }
    [Parameter] public HashSet<Guid> Marks { get; set; } = [];
    [Parameter] public EventCallback MarksChanged { get; set; }
    private IReadOnlyList<DirectoryEventRow> Events = [];
    private IReadOnlyList<LookupOption> Staff = [];
    private DirectoryEventRow? Selected;
    private string? GroupFilter;
    private Guid? OwnerFilter;
    private IEnumerable<DirectoryEventRow> VisibleEvents => Events.Where(e =>
        (GroupFilter is null || e.Group == GroupFilter) && (OwnerFilter is null || e.ResponsibleId == OwnerFilter));

    private bool Editing, Complete;
    private string Name = string.Empty, Group = string.Empty;
    private Guid? EditId, Owner;
    private DateTime? Date;

    protected override async Task LoadAsync()
    {
        Staff = await Directory.GetStaffAsync();
        await ReloadEventsAsync();
        Selected = Events.FirstOrDefault(e => e.Id == ActiveEventId);
    }

    private async Task ReloadEventsAsync()
    {
        Events = await Directory.GetEventsAsync();
        Selected = Events.FirstOrDefault(e => e.Id == Selected?.Id);
    }

    private void SelectAsync(DirectoryEventRow item) { Selected = item; Editing = false; }

    private void StartEdit(DirectoryEventRow? item)
    {
        Editing = true;
        EditId = item?.Id;
        Name = item?.Name ?? string.Empty;
        Group = item?.Group ?? GroupFilter ?? string.Empty;
        Owner = item?.ResponsibleId ?? OwnerFilter;
        Complete = item?.IsComplete ?? false;
        Date = item?.CompletedOn?.ToDateTime(TimeOnly.MinValue);
    }

    private Task SaveAsync() => RunAsync(async () =>
    {
        var id = await Directory.SaveEventAsync(new DirectoryEventRow(EditId ?? Guid.Empty, Name, Group, Owner, Complete,
            Date.HasValue ? DateOnly.FromDateTime(Date.Value) : null));
        Editing = false;
        await ReloadEventsAsync();
        Selected = Events.Single(e => e.Id == id);
    });

    private Task RemoveAsync() => RunAsync(async () =>
    {
        if (Selected is not { } item || !await MessageService.Confirm(string.Format(
            MessagesResources.Confirm_to_delete__0_, HtmlEncoder.Default.Encode(item.Name)))) return;
        await Directory.RemoveEventAsync(item.Id);
        Editing = false;
        await ReloadEventsAsync();
    });
}
