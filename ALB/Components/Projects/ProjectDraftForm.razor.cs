using ALB.AppModel.Models.ClientModels;
using ALB.AppModel.Models.ProjectModels;
using ALB.AppModel.Services.Projects;
using ALB.Components.Clients;
using ALB.Resources;

namespace ALB.Components.Projects;

public partial class ProjectDraftForm
{
    private const int NotesLines = 4;

    [Parameter] public Guid? DraftId { get; set; }
    [Parameter] public string? InitialClientId { get; set; }
    [Parameter] public string? InitialContactId { get; set; }

    private bool IsNew => DraftId is null;
    private bool Editing => IsNew || EditingDraft;
    private bool CanSave => !Busy && !string.IsNullOrWhiteSpace(Title) &&
        (IsNew ? Permissions?.CanCreate == true && Selection is not null : EditingDraft && Draft?.CanEdit == true);

    private ProjectPermissions? Permissions;
    private ProjectDraftCard? Draft;
    private ClientContactSelection? Selection;
    private ProjectParticipants? Participants;
    private bool EditingDraft;
    private string Title = string.Empty;
    private string? Notes;
    private string CancelRoute = ProjectRoutes.List;

    protected override Task OnInitializedAsync() => RunAsync(async token =>
    {
        if (!IsNew)
        {
            await LoadDraftAsync(token);
            return;
        }

        Permissions = await Projects.GetPermissionsAsync();
        if (!Permissions.CanCreate) throw new ProjectOperationException(DirectoryResources.DirectoryAccessDenied);
        if (InitialClientId is null && InitialContactId is null) return;
        if (!Guid.TryParse(InitialClientId, out var clientId))
            throw new ProjectOperationException(ProjectResources.InvalidParticipants);
        Guid? contactId = null;
        if (InitialContactId is not null)
        {
            if (!Guid.TryParse(InitialContactId, out var id))
                throw new ProjectOperationException(ProjectResources.InvalidParticipants);
            contactId = id;
        }

        await SetParticipantsAsync(new(clientId, contactId), token);
        CancelRoute = contactId.HasValue ? ContactsFind.ForClient(clientId) : ClientsFind.PageRoute;
    });

    private Task PickParticipantsAsync() => RunAsync(async token =>
    {
        var parameters = new DialogParameters<ClientContactPicker>
        {
            { picker => picker.AllowOrganizationOnly, true }
        };
        var dialog = await DialogService.ShowAsync<ClientContactPicker>(parameters, DirectoryDialogBase.EditorOptions);
        if (await dialog.Result is { Canceled: false, Data: ClientContactSelection selection } && !token.IsCancellationRequested)
            await SetParticipantsAsync(selection, token);
    });

    private async Task SetParticipantsAsync(ClientContactSelection selection, CancellationToken token)
    {
        Participants = await Projects.GetSelectionAsync(selection, LangService.CurrentLanguageId, token);
        Selection = selection;
    }

    private async Task LoadDraftAsync(CancellationToken token)
    {
        Draft = await Projects.GetDraftAsync(DraftId!.Value, LangService.CurrentLanguageId, token)
            ?? throw new ProjectOperationException(ErrorMessagesResources.RecordNotFound);
        Participants = Draft.Participants;
        Title = Draft.Title;
        Notes = Draft.Notes;
    }

    private void BeginEdit() => EditingDraft = Draft?.CanEdit == true;

    private Task CancelAsync()
    {
        if (Busy) return Task.CompletedTask;
        if (IsNew)
        {
            NavigationManager.NavigateTo(CancelRoute);
            return Task.CompletedTask;
        }
        EditingDraft = false;
        Draft = null;
        return RunAsync(LoadDraftAsync);
    }

    private Task SaveAsync() => !CanSave ? Task.CompletedTask : RunAsync(async token =>
    {
        if (IsNew)
        {
            var id = await Projects.CreateDraftAsync(Selection!, Title, Notes, token);
            if (token.IsCancellationRequested) return;
            Snackbar.Add(DirectoryResources.Saved, Severity.Success);
            NavigationManager.NavigateTo(Permissions?.CanView == true ? ProjectRoutes.Draft(id) : ProjectRoutes.List, replace: true);
            return;
        }

        var draft = Draft!;
        await Projects.UpdateDraftAsync(draft.Id, draft.Version, Title, Notes, token);
        if (token.IsCancellationRequested) return;
        EditingDraft = false;
        Draft = null;
        Snackbar.Add(DirectoryResources.Saved, Severity.Success);
        await LoadDraftAsync(token);
    }, saving: true);
}
