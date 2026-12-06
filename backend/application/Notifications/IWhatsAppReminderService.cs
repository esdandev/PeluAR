namespace PeluAR.Application.Notifications;

public interface IWhatsAppReminderService
{
    Task<int> SendDueRemindersAsync(CancellationToken cancellationToken = default);
}
