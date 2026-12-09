using ALB.AppModel.Services.Clients;

namespace ALB.Services;

internal sealed class DirectoryReviewWorker(IServiceScopeFactory scopes, IConfiguration configuration, ILogger<DirectoryReviewWorker> logger) : BackgroundService
{
    private static readonly TimeSpan DefaultInterval = TimeSpan.FromMinutes(5);
    private const string IntervalSetting = "ClientDirectory:ReviewInterval";
    private const string ReviewLog = "Could not reconcile recipients for open client reviews.";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = configuration.GetValue(IntervalSetting, DefaultInterval);
        using var timer = new PeriodicTimer(interval > TimeSpan.Zero ? interval : DefaultInterval);
        do
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<ClientDirectoryService>().ReconcileOpenReviewsAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (Exception exception) { logger.LogError(exception, ReviewLog); }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
