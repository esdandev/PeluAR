using PeluAR.Application.Common;
using PeluAR.Domain.Entities;
using PeluAR.Domain.Enums;

namespace PeluAR.Application.Notifications;

public sealed class WhatsAppReminderService(
    IRepository<Appointment> appointments,
    IRepository<Client> clients,
    IUnitOfWork unitOfWork,
    IWhatsAppSender sender,
    WhatsAppOptions options,
    TimeProvider timeProvider) : IWhatsAppReminderService
{
    private static readonly TimeSpan FiveHours = TimeSpan.FromHours(5);
    private static readonly TimeSpan OneDay = TimeSpan.FromHours(24);

    public async Task<int> SendDueRemindersAsync(CancellationToken cancellationToken = default)
    {
        if (!options.Enabled) return 0;

        var now = timeProvider.GetUtcNow();
        var windowEnd = now + OneDay;
        var candidates = await appointments.ListTrackedAsync(
            x => (x.Status == AppointmentStatus.Scheduled || x.Status == AppointmentStatus.Confirmed) && x.StartAt > now && x.StartAt <= windowEnd,
            cancellationToken);

        var sent = 0;
        var changed = false;

        foreach (var appointment in candidates)
        {
            var untilStart = appointment.StartAt - now;
            var client = await clients.GetByIdAsync(appointment.ClientId, cancellationToken);
            if (client is null) continue;

            if (untilStart <= FiveHours)
            {
                if (appointment.Reminder5hSentAt is not null) continue;
                if (await sender.SendAsync(client.Phone, BuildMessage(appointment), cancellationToken))
                {
                    appointment.TryMarkReminder5hSent(now);
                    sent++;
                    changed = true;
                }
            }
            else
            {
                if (appointment.Reminder24hSentAt is not null) continue;
                if (await sender.SendAsync(client.Phone, BuildMessage(appointment), cancellationToken))
                {
                    appointment.TryMarkReminder24hSent(now);
                    sent++;
                    changed = true;
                }
            }
        }

        if (changed) await unitOfWork.SaveChangesAsync(cancellationToken);
        return sent;
    }

    private static string BuildMessage(Appointment appointment)
    {
        var local = TimeZoneInfo.ConvertTime(appointment.StartAt, SalonTime.Zone);
        return $"Recordatorio: tenés un turno en PeluAR el {local:dd/MM/yyyy} a las {local:HH:mm}.";
    }
}
