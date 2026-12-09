using ALB.AppModel.Models.ClientModels;
using ALB.CommonLibrary;
using ALB.DataModel.ClientModels;
using ALB.IdentityModel.Services;
using ALB.Resources;
using ALB.Services;
using System.Security.Claims;

namespace ALB.Components.Clients;

public partial class ContactList : IDisposable
{
    // Ключ существующего пользовательского хранилища сохраняет активное событие и отметки после разделения форм.
    private const string BrowserStateKey = "ClientDirectoryWorkspace";

    [Parameter] public Guid? InitialClientId { get; set; }

    private ContactFilter ContactInput { get; } = new();
    private ContactFilter AppliedContacts { get; set; } = new();
    private IReadOnlyList<LookupOption> Profiles { get; set; } = [];
    private ContactRow? Person { get; set; }
    private LookupOption? ContactOrganization { get; set; }
    private DirectoryEventRow? ActiveEvent { get; set; }
    private HashSet<Guid> Marked { get; set; } = [];
    private bool SavedMarksLoaded { get; set; }
    private bool CanExportMailing { get; set; }
    private bool MailingOnlyWithEmail { get; set; } = true;
    private bool MailingExcludeRu { get; set; } = true;
    private int ContactVersion { get; set; }
    private DirectoryScrollBuffer<ContactRow>? ContactRows { get; set; }
    private DateTime? CreatedAfter
    {
        get => ContactInput.CreatedAfter?.ToDateTime(TimeOnly.MinValue);
        set => ContactInput.CreatedAfter = value.HasValue ? DateOnly.FromDateTime(value.Value) : null;
    }

    private IReadOnlyList<TextField> ContactFields =>
    [
        new(DirectoryResources.JobTitle, () => ContactInput.JobTitle, value => ContactInput.JobTitle = value)
    ];

    protected override async Task InitializeAsync(ClaimsPrincipal principal)
    {
        CanExportMailing = DirectoryRights.Allows(principal, DirectoryRights.ExportMailing);
        var language = LangService.CurrentLanguageId;
        ContactInput.Language = language;
        if (InitialClientId is { } clientId)
        {
            ContactOrganization = await Directory.GetOrganizationChoiceAsync(clientId, language);
            if (ContactOrganization is null) Error = ErrorMessagesResources.RecordNotFound;
        }
        // Указанный в ссылке GUID ограничивает выборку даже при удалённой или отсутствующей организации.
        AppliedContacts = ContactInput with { ShowDeleted = ShowDeleted, ClientId = InitialClientId };
        Profiles = await Directory.GetLookupsAsync(DirectoryLookupKind.Profile, language);
        RefreshContacts();
    }

    protected override void OnParametersSet()
    {
        if (!Ready || AppliedContacts.ShowDeleted == ShowDeleted) return;
        AppliedContacts = AppliedContacts with { ShowDeleted = ShowDeleted };
        RefreshContacts();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (PickMode || !Ready || SavedMarksLoaded || Busy) return;
        SavedMarksLoaded = true;

        await RunAsync(async () =>
        {
            var stored = await LocalStorage.GetAsync<BrowserState>(BrowserStateKey);
            if (!stored.Success || stored.Value is not { } state) return;
            Marked = state.Marks.ToHashSet();
            if (state.EventId is { } eventId)
                ActiveEvent = (await Directory.GetEventsAsync()).FirstOrDefault(item => item.Id == eventId);
        });
        StateHasChanged();
    }

    private Task<GridData<ContactRow>> ReadContactsAsync(GridStateVirtualize<ContactRow> _, CancellationToken token, ListOptions options) =>
        Ready && ContactRows is { } rows ? rows.ReadAsync(options, token) : Task.FromResult(new GridData<ContactRow> { Items = [] });

    protected override void ApplySearch()
    {
        AppliedContacts = ContactInput with { ShowDeleted = ShowDeleted, ClientId = ContactOrganization?.Id };
        RefreshContacts();
    }

    private void SelectContact(ContactRow? row) => Person = row;

    private string ContactRowClass(ContactRow row, int _) => row.Id == Person?.Id ? SelectedRowCssClass : string.Empty;

    private Task OpenContactAsync(Guid? id) => RunAsync(async () =>
    {
        var parameters = new DialogParameters<ContactEditor>
        {
            { editor => editor.ContactId, id }, { editor => editor.ClientId, ContactOrganization?.Id }
        };
        var dialog = await DialogService.ShowAsync<ContactEditor>(parameters, DirectoryDialogBase.EditorOptions);
        if (await dialog.Result is { Canceled: false }) RefreshContacts();
    });

    private async Task<IEnumerable<string>> FindDepartmentsAsync(string? value, CancellationToken token)
    {
        if (ContactOrganization is null) return [];
        return (await Directory.GetDepartmentsAsync(ContactOrganization.Id, token)).Where(department =>
            string.IsNullOrWhiteSpace(value) || department.Contains(value, StringComparison.CurrentCultureIgnoreCase));
    }

    private Task ChooseContactAsync() => Person is { IsDeleted: false } row
        ? ChooseAsync(new ClientContactSelection(row.ClientId, row.Id)) : Task.CompletedTask;

    private Task ChangeContactStateAsync() => RunAsync(async () =>
    {
        if (Person is not { } row || !await ConfirmStateAsync(row.Name, row.IsDeleted)) return;
        await Directory.SetContactDeletedAsync(row.Id, !row.IsDeleted);
        if (!row.IsDeleted && Marked.Remove(row.Id)) await SaveBrowserStateAsync();
        RefreshContacts();
    });

    private Task OpenEventsAsync() => RunAsync(async () =>
    {
        var parameters = new DialogParameters<DirectoryEventsDialog>
        {
            { dialog => dialog.ActiveEventId, ActiveEvent?.Id },
            { dialog => dialog.Marks, Marked },
            { dialog => dialog.MarksChanged, EventCallback.Factory.Create(this, SaveBrowserStateAsync) }
        };
        var dialog = await DialogService.ShowAsync<DirectoryEventsDialog>(parameters, DirectoryDialogBase.EditorOptions);
        var result = await dialog.Result;
        if (result is { Canceled: false }) ActiveEvent = result.Data as DirectoryEventRow;
        if (ActiveEvent is not null)
            ActiveEvent = (await Directory.GetEventsAsync()).FirstOrDefault(item => item.Id == ActiveEvent.Id);
        await SaveBrowserStateAsync();
        RefreshContacts();
    });

    private Task AddMarkedToEventAsync() => RunAsync(async () =>
    {
        if (ActiveEvent is not { } active) return;
        await Directory.AddEventContactsAsync(active.Id, Marked);
        RefreshContacts();
    });

    private Task MarkAsync(Guid id, bool selected)
    {
        if (selected) Marked.Add(id);
        else Marked.Remove(id);
        return SaveBrowserStateAsync();
    }

    private Task ClearMarksAsync()
    {
        Marked.Clear();
        return SaveBrowserStateAsync();
    }

    private Task MarkResultsAsync() => RunAsync(async () =>
    {
        // В Access отмечался весь RecordsetClone, включая строки за пределами видимой страницы.
        Marked.UnionWith(await Directory.GetMatchingContactIdsAsync(AppliedContacts));
        await SaveBrowserStateAsync();
    });

    private async Task SaveBrowserStateAsync()
    {
        if (!PickMode)
            await LocalStorage.SetAsync(BrowserStateKey, new BrowserState(ActiveEvent?.Id, Marked.ToArray()));
    }

    private Task ExportContactsAsync() => RunAsync(async () => await DirectoryBrowserFile.DownloadAsync(JSRuntime,
        await Directory.ExportContactsAsync(AppliedContacts, false)));

    private Task ExportMailingAsync() => RunAsync(async () => await DirectoryBrowserFile.DownloadAsync(JSRuntime,
        await Directory.ExportContactsAsync(ContactInput with { OnlyWithEmail = MailingOnlyWithEmail, ExcludeRu = MailingExcludeRu }, true)));

    private void RefreshContacts()
    {
        Person = null;
        // Фильтр и загруженные строки живут вместе до следующего поиска или изменения списка.
        ContactRows?.Dispose();
        var filter = AppliedContacts;
        ContactRows = new((options, token, total) => Directory.SearchContactsAsync(filter, options, token, total), Log);
        ContactVersion++;
    }

    public void Dispose() => ContactRows?.Dispose();

    private sealed record BrowserState(Guid? EventId, Guid[] Marks)
    {
        public BrowserState() : this(null, []) { }
    }
}
