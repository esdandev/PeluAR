using PeluAR.Application.Appointments;

namespace PeluAR.Api.Infrastructure;

public sealed class NoShowBackgroundService(IServiceScopeFactory scopeFactory, ILogger<NoShowBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await RunAsync(stoppingToken);

        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(5));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await RunAsync(stoppingToken);
        }
    }

    private async Task RunAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<INoShowService>();
            var count = await service.MarkNoShowsAsync(cancellationToken);
            if (count > 0) logger.LogInformation("Marked {Count} appointments as no-show.", count);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Shutdown.
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "No-show sweep failed.");
        }
    }
}
