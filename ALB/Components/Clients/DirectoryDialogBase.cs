using ALB.AppModel.Services.Clients;
using ALB.Resources;
using ALB.IdentityModel.Services;

namespace ALB.Components.Clients;

public abstract class DirectoryDialogBase : ComponentBase
{
    private const string ErrorLog = "The directory operation in {Component} failed.";
    internal static readonly DialogOptions EditorOptions = new()
    {
        FullWidth = true, MaxWidth = MaxWidth.Large, BackdropClick = false, CloseOnEscapeKey = false
    };

    [CascadingParameter] protected IMudDialogInstance Dialog { get; set; } = null!;
    [Inject] private ILogger<DirectoryDialogBase> Logger { get; set; } = null!;
    [Inject] private ClientDirectoryService Access { get; set; } = null!;
    protected bool Busy { get; private set; }
    protected string? Error { get; private set; }
    protected bool CanEdit { get; private set; }

    protected sealed override Task OnInitializedAsync() => RunAsync(async () =>
    {
        CanEdit = DirectoryRights.Allows(await Access.GetPrincipalAsync(), DirectoryRights.Edit);
        await LoadAsync();
    });

    protected abstract Task LoadAsync();

    protected async Task RunAsync(Func<Task> action)
    {
        if (Busy) return;
        Busy = true;
        Error = null;
        try { await action(); }
        catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException) { Error = DirectoryResources.RecordChanged; }
        catch (InvalidOperationException exception) { Error = exception.Message; }
        catch (Exception exception)
        {
            Logger.LogError(exception, ErrorLog, GetType().Name);
            Error = ErrorMessagesResources.Error_saving_record;
        }
        finally { Busy = false; }
    }

    protected void Close() => Dialog.Cancel();
}
