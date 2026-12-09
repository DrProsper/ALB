using ALB.AppModel.Services.Projects;
using ALB.Resources;
using Microsoft.EntityFrameworkCore;

namespace ALB.Components.Projects;

public abstract class ProjectCardBase : ComponentBase, IDisposable
{
    private readonly CancellationTokenSource lifetime = new();
    private bool disposed;

    [Inject] private ILogger<ProjectCardBase> Logger { get; set; } = null!;
    protected bool Busy { get; private set; }
    protected string? Error { get; private set; }

    protected async Task RunAsync(Func<CancellationToken, Task> action, bool saving = false)
    {
        if (Busy || disposed) return;
        var token = lifetime.Token;
        Busy = true;
        Error = null;
        try { await action(token); }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (ProjectOperationException exception) { Error = exception.Message; }
        catch (DbUpdateConcurrencyException) { Error = DirectoryResources.RecordChanged; }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Project card operation failed in {Component}.", GetType().Name);
            Error = saving ? ErrorMessagesResources.Error_saving_record : ProjectResources.LoadFailed;
        }
        finally { Busy = false; }
    }

    public void Dispose()
    {
        disposed = true;
        lifetime.Cancel();
        lifetime.Dispose();
    }
}
