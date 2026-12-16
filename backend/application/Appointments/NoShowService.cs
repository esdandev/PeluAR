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
            x => (x.Status == AppointmentStatus.Scheduled || x.Status == AppointmentStatus.Confirmed) && x.StartAt <= cutoff,
            cancellationToken);

        foreach (var appointment in candidates) appointment.MarkNoShow();

        if (candidates.Count > 0) await unitOfWork.SaveChangesAsync(cancellationToken);
        return candidates.Count;
    }
}
