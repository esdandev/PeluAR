using PeluAR.Domain.Entities;
using PeluAR.Domain.Enums;

namespace PeluAR.Application.Appointments;

public static class AppointmentMapper
{
    public static AppointmentResponse Map(Appointment appointment, Client client, Service service, Professional professional)
    {
        return new AppointmentResponse(
            appointment.Id,
            appointment.BranchId,
            client.Id,
            client.FullName,
            client.Phone,
            service.Id,
            service.Name,
            professional.Id,
            professional.FullName,
            appointment.StartAt,
            appointment.EndAt,
            appointment.DurationMinutes,
            appointment.BufferMinutes,
            appointment.Price,
            ToApiStatus(appointment.Status));
    }

    public static string ToApiStatus(AppointmentStatus status)
    {
        return status switch
        {
            AppointmentStatus.Scheduled => "scheduled",
            AppointmentStatus.Confirmed => "confirmed",
            AppointmentStatus.Attended => "attended",
            AppointmentStatus.Cancelled => "cancelled",
            AppointmentStatus.NoShow => "no_show",
            _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
        };
    }

    public static bool TryParseApiStatus(string? value, out AppointmentStatus status)
    {
        switch (value?.Trim().ToLowerInvariant())
        {
            case "scheduled":
                status = AppointmentStatus.Scheduled;
                return true;
            case "confirmed":
                status = AppointmentStatus.Confirmed;
                return true;
            case "attended":
                status = AppointmentStatus.Attended;
                return true;
            case "cancelled":
                status = AppointmentStatus.Cancelled;
                return true;
            case "no_show":
                status = AppointmentStatus.NoShow;
                return true;
            default:
                status = default;
                return false;
        }
    }
}
