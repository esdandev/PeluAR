namespace PeluAR.Application.Notifications;

public interface IWhatsAppSender
{
    Task<bool> SendAsync(string phone, string message, CancellationToken cancellationToken = default);
}
