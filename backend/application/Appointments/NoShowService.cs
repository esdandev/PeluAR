using PeluAR.Application.Common;
using PeluAR.Domain.Entities;
using PeluAR.Domain.Enums;

namespace PeluAR.Application.Appointments;

public sealed class NoShowService(IRepository<Appointment> appointments, IUnitOfWork unitOfWork, TimeProvider timeProvider) : INoShowService
{
    private static readonly TimeSpan GracePeriod = TimeSpan.FromHours(2);

    public async Task<int> MarkNoShowsAsync(CancellationToken cancellationToken = default)
    {
        var cutoff = timeProvider.GetUtcNow() - GracePeriod;
        var candidates = await appointments.ListTrackedAsync(
            x => x.Status == AppointmentStatus.Scheduled || x.Status == AppointmentStatus.Confirmed,
            cancellationToken);

        // shortcut: cutoff filtering is in memory for SQLite compatibility; move to provider-side filters when volume grows.
        var expired = candidates.Where(x => x.StartAt <= cutoff).ToList();
        foreach (var appointment in expired) appointment.MarkNoShow();

        if (expired.Count > 0) await unitOfWork.SaveChangesAsync(cancellationToken);
        return expired.Count;
    }
}
