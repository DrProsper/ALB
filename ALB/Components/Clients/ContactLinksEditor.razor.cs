using ALB.AppModel.Models.ClientModels;
using ALB.DataModel.ClientModels;

namespace ALB.Components.Clients;

public partial class ContactLinksEditor
{
    [Parameter, EditorRequired] public ContactLinksDraft Draft { get; set; } = null!;
    [Parameter] public bool ReadOnly { get; set; }
    private IReadOnlyList<LookupOption> Events = [], Equipment = [];
    private IReadOnlyList<LookupOption> AvailableEvents => Events.Where(e => Draft.Events.All(x => x.EventId != e.Id)).ToArray();
    private Guid? EventId, EquipmentId, Editing;
    private int? Quantity;
    private bool Competitor;
    protected override async Task OnInitializedAsync()
    {
        await ReloadEventsAsync();
        Equipment = (await Directory.GetLookupsAsync(DirectoryLookupKind.Equipment, LangService.CurrentLanguageId))
            .Select(e => e with { Name = string.Join(" / ", new[] { e.Category, e.Subcategory, e.Name }.Where(n => !string.IsNullOrWhiteSpace(n))) }).ToArray();
    }
    private async Task ReloadEventsAsync() => Events = (await Directory.GetEventsAsync()).Select(e => new LookupOption(e.Id, e.Name)).ToArray();
    private async Task EditEventsAsync()
    {
        var dialog = await DialogService.ShowAsync<DirectoryEventsDialog>(new DialogParameters(), DirectoryDialogBase.EditorOptions);
        var result = await dialog.Result;
        await ReloadEventsAsync();
        if (result?.Data is DirectoryEventRow e && Draft.Events.All(x => x.EventId != e.Id)) { EventId = e.Id; AddEvent(); }
    }
    private void AddEvent()
    {
        if (AvailableEvents.FirstOrDefault(e => e.Id == EventId) is { } e) Draft.Events.Add(new(e.Id,e.Name,false,false));
        EventId = null;
    }
    private void ChangeEvent(ContactEventRow old, ContactEventRow next) => Draft.Events[Draft.Events.IndexOf(old)] = next;
    private void Edit(EquipmentRow row)
    {
        Editing = row.Id; EquipmentId = row.EquipmentId; Quantity = row.Quantity; Competitor = row.Competitor;
    }
    private void ApplyEquipment()
    {
        if (Equipment.FirstOrDefault(e => e.Id == EquipmentId) is not { } option) return;
        var item = new EquipmentRow(Editing ?? Guid.NewGuid(), option.Id, option.Name, Quantity, Competitor);
        var index = Draft.Equipment.FindIndex(e => e.Id == Editing);
        if (index >= 0) Draft.Equipment[index] = item; else Draft.Equipment.Add(item);
        Editing = EquipmentId = null; Quantity = null;
    }
}
