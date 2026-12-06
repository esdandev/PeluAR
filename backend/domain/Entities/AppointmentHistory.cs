namespace PeluAR.Domain.Entities;

public sealed class AppointmentHistory
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid AppointmentId { get; private set; }
    public DateTimeOffset PreviousStartAt { get; private set; }
    public DateTimeOffset PreviousEndAt { get; private set; }
    public Guid PreviousProfessionalId { get; private set; }
    public DateTimeOffset ChangedAt { get; private set; }

    public AppointmentHistory(Guid appointmentId, DateTimeOffset previousStartAt, DateTimeOffset previousEndAt, Guid previousProfessionalId, DateTimeOffset changedAt)
    {
        AppointmentId = Guard.NotEmpty(appointmentId, nameof(appointmentId));
        PreviousStartAt = previousStartAt.ToUniversalTime();
        PreviousEndAt = previousEndAt.ToUniversalTime();
        PreviousProfessionalId = Guard.NotEmpty(previousProfessionalId, nameof(previousProfessionalId));
        ChangedAt = changedAt.ToUniversalTime();
    }
}
