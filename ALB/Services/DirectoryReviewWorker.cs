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
        try
        {
            do
            {
                try
                {
                    await using var scope = scopes.CreateAsyncScope();
                    await scope.ServiceProvider.GetRequiredService<ClientDirectoryService>().ReconcileOpenReviewsAsync(stoppingToken);
                }
                catch (Exception exception) when (exception is not OperationCanceledException || !stoppingToken.IsCancellationRequested)
                {
                    logger.LogError(exception, ReviewLog);
                }
            } while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // При остановке хоста отменяется и текущая сверка, и ожидание таймера.
        }
    }
}
