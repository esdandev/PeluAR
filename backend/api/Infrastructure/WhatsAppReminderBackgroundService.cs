using PeluAR.Application.Notifications;

namespace PeluAR.Api.Infrastructure;

public sealed class WhatsAppReminderBackgroundService(IServiceScopeFactory scopeFactory, ILogger<WhatsAppReminderBackgroundService> logger) : BackgroundService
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
            var service = scope.ServiceProvider.GetRequiredService<IWhatsAppReminderService>();
            var count = await service.SendDueRemindersAsync(cancellationToken);
            if (count > 0) logger.LogInformation("Sent {Count} WhatsApp reminders.", count);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Shutdown.
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "WhatsApp reminder sweep failed.");
        }
    }
}
