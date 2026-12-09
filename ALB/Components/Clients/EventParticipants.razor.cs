using ALB.AppModel.Models.ClientModels;
using ALB.DataModel.Localization;
using ALB.IdentityModel.Services;
using ALB.Resources;
using ALB.Services;
using Microsoft.JSInterop;

namespace ALB.Components.Clients;

public partial class EventParticipants
{
    [Parameter, EditorRequired] public Guid EventId { get; set; }
    [Parameter, EditorRequired] public HashSet<Guid> Marks { get; set; } = [];
    [Parameter] public EventCallback MarksChanged { get; set; }
    [Parameter] public EventCallback OnMembershipChanged { get; set; }
    [Parameter] public bool CanEdit { get; set; }
    private IReadOnlyList<ParticipantRow> Rows = [];
    private string? Search, Error;
    private bool Incomplete, Unprinted, CanExport, CanShark, Busy;
    private IEnumerable<ParticipantRow> Filtered => Rows.Where(r =>
        (!Incomplete || !r.Complete) && (!Unprinted || !r.Printed) &&
        (string.IsNullOrWhiteSpace(Search) || r.Name.Contains(Search.Trim(), StringComparison.CurrentCultureIgnoreCase)));
    private Guid[] Selected => Filtered.Where(r => Marks.Contains(r.ContactId)).Select(r => r.ContactId).ToArray();

    protected override async Task OnInitializedAsync()
    {
        var principal = await Directory.GetPrincipalAsync();
        CanExport = DirectoryRights.Allows(principal, DirectoryRights.ExportEvent);
        CanShark = DirectoryRights.Allows(principal, DirectoryRights.ExportShark);
        await RunAsync(ReloadAsync);
    }

    private async Task ReloadAsync() => Rows = await Directory.GetParticipantsAsync(EventId);

    private Task MarkAsync(Guid id, bool value)
    {
        if (value) Marks.Add(id); else Marks.Remove(id);
        return MarksChanged.InvokeAsync();
    }

    private Task MarkEventAsync(bool value)
    {
        var eventContacts = Rows.Select(r => r.ContactId);
        if (value) Marks.UnionWith(eventContacts); else Marks.ExceptWith(eventContacts);
        return MarksChanged.InvokeAsync();
    }

    private Task AddAsync() => RunAsync(async () =>
    {
        await Directory.AddEventContactsAsync(EventId, Marks);
        await ReloadAsync();
        await OnMembershipChanged.InvokeAsync();
    });

    private Task RemoveAsync() => RunAsync(async () =>
    {
        var ids = Selected;
        if (!await MessageService.Confirm(DirectoryResources.ConfirmRemoveParticipants)) return;
        await Directory.RemoveEventContactsAsync(EventId, ids);
        Marks.ExceptWith(ids);
        await MarksChanged.InvokeAsync();
        await ReloadAsync();
        await OnMembershipChanged.InvokeAsync();
    });

    private Task StateAsync(ParticipantRow row, bool? complete, bool? printed) => RunAsync(async () =>
    {
        await Directory.SetEventContactStateAsync(EventId, row.ContactId, complete, printed);
        await ReloadAsync();
    });

    private Task SetLanguageAsync(ParticipantRow row, LanguageId language) => RunAsync(async () =>
    {
        await Directory.SetParticipantLanguageAsync(EventId, row.ContactId, language);
        await ReloadAsync();
    });

    private Task ExportAsync(bool shark) => RunAsync(async () =>
    {
        var ids = Selected;
        await DirectoryBrowserFile.DownloadAsync(JSRuntime, await Directory.ExportParticipantsAsync(EventId, ids, shark));
        if (shark) await Directory.MarkSharkExportedAsync(EventId, ids);
        await ReloadAsync();
    });

    private Task PrintAsync() => RunAsync(async () =>
    {
        var labels = Filtered.Where(r => !r.Printed && Marks.Contains(r.ContactId)).ToArray();
        if (labels.Length == 0) throw new InvalidOperationException(DirectoryResources.NoLabels);
        await using var module = await JSRuntime.InvokeAsync<IJSObjectReference>("import", DirectoryBrowserFile.ModulePath);
        await module.InvokeVoidAsync("printLabels", DirectoryResources.PrintLabels, DirectoryResources.LabelRecipient,
            DirectoryResources.LabelDestination, labels.Select(r => new[] { r.Name, r.JobTitle, r.ClientName, r.Address }).ToArray());
        // Браузер сообщает о закрытии предпросмотра и при отмене. Отметку ставит явное подтверждение пользователя.
        if (await MessageService.Confirm(DirectoryResources.ConfirmLabelsPrinted))
            await Directory.MarkLabelsPrintedAsync(EventId, labels.Select(r => r.ContactId).ToArray());
        await ReloadAsync();
    });

    private Task EditAsync(ParticipantRow item, bool client) => RunAsync(async () =>
    {
        var dialog = client
            ? await DialogService.ShowAsync<OrganizationEditor>(new DialogParameters<OrganizationEditor> { { x => x.ClientId, item.ClientId } }, DirectoryDialogBase.EditorOptions)
            : await DialogService.ShowAsync<ContactEditor>(new DialogParameters<ContactEditor> { { x => x.ContactId, item.ContactId } }, DirectoryDialogBase.EditorOptions);
        await dialog.Result;
        await ReloadAsync();
    });

    private async Task RunAsync(Func<Task> action)
    {
        if (Busy) return;
        Busy = true;
        Error = null;
        try { await action(); }
        catch (InvalidOperationException exception) { Error = exception.Message; }
        catch (Exception exception) { Log.LogError(exception, nameof(EventParticipants)); Error = ErrorMessagesResources.Error_saving_record; }
        finally { Busy = false; }
    }
}
