using ALB.AppModel.Models.ClientModels;
using ALB.AppModel.Services.Clients;
using ALB.DataModel.Localization;
using ALB.DataModel.Users;
using ALB.IdentityModel.Services;
using ALB.Resources;
using ALB.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace ALB.Components.Clients;

public abstract class DirectoryListBase : ComponentBase
{
    private const string OperationErrorLog = "The directory operation in {Component} failed.";
    private const string EnterKey = "Enter";
    protected const int ListHeight = 465;
    // Соседние строки остаются отрисованными, пока Blazor получает следующий диапазон.
    protected const int DirectoryOverscanCount = 18;
    protected const string SelectedRowCssClass = "selected";
    protected static readonly LanguageId[] SearchLanguages = [LanguageId.Russian, LanguageId.English, LanguageId.Ukrain];

    [Parameter] public EventCallback<ClientContactSelection> OnSelected { get; set; }
    [CascadingParameter(Name = nameof(UserSettings))] private UserSettings? Settings { get; set; }
    [Inject] private ClientDirectoryService Access { get; set; } = null!;
    [Inject] private IDialogEditorService Dialogs { get; set; } = null!;
    [Inject] private IMessageService Messages { get; set; } = null!;
    [Inject] private ILogger<DirectoryListBase> Logger { get; set; } = null!;

    protected bool PickMode => OnSelected.HasDelegate;
    protected bool ShowDeleted => !PickMode && Settings?.ShowDeletedRecords == true;
    protected bool CanEdit { get; private set; }
    protected bool CanCreateProject { get; private set; }
    protected bool CanExportList { get; private set; }
    protected bool Ready { get; private set; }
    protected bool Busy { get; private set; }
    protected string? Error { get; set; }

    protected sealed override Task OnInitializedAsync() => RunAsync(async () =>
    {
        var principal = await Access.GetPrincipalAsync();
        CanEdit = DirectoryRights.Allows(principal, DirectoryRights.Edit);
        CanCreateProject = DirectoryRights.Allows(principal, DirectoryRights.CreateProject);
        CanExportList = DirectoryRights.Allows(principal, DirectoryRights.ExportList);
        await InitializeAsync(principal);
        Ready = true;
    });

    protected abstract Task InitializeAsync(ClaimsPrincipal principal);
    protected abstract void ApplySearch();

    protected void SearchAsync()
    {
        Error = null;
        ApplySearch();
    }

    protected void SearchOnEnterAsync(KeyboardEventArgs args)
    {
        if (args.Key == EnterKey) SearchAsync();
    }

    protected Task ChooseAsync(ClientContactSelection selection) => RunAsync(async () =>
    {
        await Access.ReviewSelectionAsync(selection.ClientId);
        await OnSelected.InvokeAsync(selection);
    });

    protected Task<bool> ConfirmStateAsync(string name, bool isDeleted) => Messages.Confirm(string.Format(
        isDeleted ? DirectoryResources.ConfirmRestore : MessagesResources.Confirm_to_delete__0_, HtmlEncoder.Default.Encode(name)));

    protected Task StartProjectAsync(Guid clientId, Guid? contactId, string label) =>
        Dialogs.ShowAsync<StartProjectDialog>(new DialogParameters<StartProjectDialog>
        {
            { dialog => dialog.Selection, new ClientContactSelection(clientId, contactId) }, { dialog => dialog.Organization, label }
        }, DirectoryDialogBase.EditorOptions);

    protected Task OpenNotificationsAsync() =>
        Dialogs.ShowAsync<DirectoryNotificationsDialog>(new DialogParameters(), DirectoryDialogBase.EditorOptions);

    protected async Task RunAsync(Func<Task> action)
    {
        if (Busy) return;
        Busy = true;
        Error = null;
        try { await action(); }
        catch (DbUpdateConcurrencyException) { Error = DirectoryResources.RecordChanged; }
        catch (InvalidOperationException exception) { Error = exception.Message; }
        catch (Exception exception)
        {
            Logger.LogError(exception, OperationErrorLog, GetType().Name);
            Error = ErrorMessagesResources.Error_saving_record;
        }
        finally { Busy = false; }
    }
}
