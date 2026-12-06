using PeluAR.Application.Notifications;

namespace PeluAR.Api.Infrastructure;

public sealed class LoggingWhatsAppSender(ILogger<LoggingWhatsAppSender> logger) : IWhatsAppSender
{
    public Task<bool> SendAsync(string phone, string message, CancellationToken cancellationToken = default)
    {
        logger.LogWarning("WhatsApp provider is not configured; message was not sent (phone {MaskedPhone}).", MaskPhone(phone));
        return Task.FromResult(false);
    }

    private static string MaskPhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone) || phone.Length <= 4) return "****";
        return $"***{phone[^4..]}";
    }
}
