namespace ZenMoney.Worker;

using Microsoft.Extensions.Options;
using ZenMoney.Worker.ZenMoneyApi;

public class Worker(
    ILogger<Worker> logger,
    ZenMoneyClient zenMoneyClient,
    IOptions<ZenMoneySettings> settings) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = TimeSpan.FromMinutes(Math.Max(1, settings.Value.IntervalMinutes));
        using var timer = new PeriodicTimer(interval);

        long currentClientTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        // TODO: In the future, store this variable in a database to persist state across restarts.
        long serverTimestamp = 0;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var diff = await zenMoneyClient.GetDiffAsync(
                    currentClientTimestamp,
                    serverTimestamp,
                    stoppingToken);

                if (diff is not null)
                {
                    serverTimestamp = diff.ServerTimestamp;
                    logger.LogInformation(
                        "ZenMoney diff pulled. serverTimestamp={serverTimestamp}",
                        serverTimestamp);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "ZenMoney diff request failed");
            }

            var hasNextTick = await timer.WaitForNextTickAsync(stoppingToken);
            if (!hasNextTick)
            {
                break;
            }
        }
    }
}
