using PeluAR.Domain.Enums;

namespace PeluAR.Domain.Entities;

public sealed class Appointment
{
    private readonly List<AppointmentHistory> _history = [];

    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid BranchId { get; private set; }
    public Guid ClientId { get; private set; }
    public Guid ServiceId { get; private set; }
    public Guid ProfessionalId { get; private set; }
    public DateTimeOffset StartAt { get; private set; }
    public DateTimeOffset EndAt { get; private set; }
    public int DurationMinutes { get; private set; }
    public int BufferMinutes { get; private set; }
    public decimal Price { get; private set; }
    public AppointmentStatus Status { get; private set; }
    public DateTimeOffset? Reminder24hSentAt { get; private set; }
    public DateTimeOffset? Reminder5hSentAt { get; private set; }
    public IReadOnlyCollection<AppointmentHistory> History => _history;

    private Appointment()
    {
    }

    public Appointment(Guid branchId, Guid clientId, Guid serviceId, Guid professionalId, DateTimeOffset startAt, int durationMinutes, decimal price, AppointmentStatus initialStatus = AppointmentStatus.Scheduled, int bufferMinutes = 0)
    {
        BranchId = Guard.NotEmpty(branchId, nameof(branchId));
        ClientId = Guard.NotEmpty(clientId, nameof(clientId));
        ServiceId = Guard.NotEmpty(serviceId, nameof(serviceId));
        ProfessionalId = Guard.NotEmpty(professionalId, nameof(professionalId));
        StartAt = startAt.ToUniversalTime();
        DurationMinutes = Guard.Positive(durationMinutes, nameof(durationMinutes));
        if (bufferMinutes < 0) throw new DomainException("BufferMinutes cannot be negative.");
        BufferMinutes = bufferMinutes;
        EndAt = StartAt.AddMinutes(DurationMinutes);
        Price = Guard.NotNegative(price, nameof(price));
        if (initialStatus is not (AppointmentStatus.Scheduled or AppointmentStatus.Confirmed))
            throw new DomainException("Initial status must be Scheduled or Confirmed.");
        Status = initialStatus;
    }

    public void Confirm()
    {
        EnsureStatus(AppointmentStatus.Scheduled, nameof(Confirm));
        Status = AppointmentStatus.Confirmed;
    }

    public void Cancel()
    {
        EnsureActive(nameof(Cancel));
        Status = AppointmentStatus.Cancelled;
    }

    public void MarkAttended()
    {
        EnsureStatus(AppointmentStatus.Confirmed, nameof(MarkAttended));
        Status = AppointmentStatus.Attended;
    }

    public void MarkNoShow()
    {
        EnsureActive(nameof(MarkNoShow));
        Status = AppointmentStatus.NoShow;
    }

    public bool TryMarkReminder24hSent(DateTimeOffset sentAt)
    {
        if (Reminder24hSentAt is not null) return false;
        Reminder24hSentAt = sentAt.ToUniversalTime();
        return true;
    }

    public bool TryMarkReminder5hSent(DateTimeOffset sentAt)
    {
        if (Reminder5hSentAt is not null) return false;
        Reminder5hSentAt = sentAt.ToUniversalTime();
        return true;
    }

    public void Reschedule(DateTimeOffset newStartAt, Guid newProfessionalId, DateTimeOffset changedAt)
    {
        EnsureActive(nameof(Reschedule));
        var professionalId = Guard.NotEmpty(newProfessionalId, nameof(newProfessionalId));
        var previousStartAt = StartAt;
        var previousEndAt = EndAt;
        var previousProfessionalId = ProfessionalId;
        var utcStart = newStartAt.ToUniversalTime();

        _history.Add(new AppointmentHistory(Id, previousStartAt, previousEndAt, previousProfessionalId, changedAt));

        StartAt = utcStart;
        EndAt = utcStart.AddMinutes(DurationMinutes);
        ProfessionalId = professionalId;
        Reminder24hSentAt = null;
        Reminder5hSentAt = null;
    }

    private void EnsureStatus(AppointmentStatus expected, string operation)
    {
        if (Status != expected)
            throw new DomainException($"Cannot {operation} an appointment in status {Status}.");
    }

    private void EnsureActive(string operation)
    {
        if (Status is not (AppointmentStatus.Scheduled or AppointmentStatus.Confirmed))
            throw new DomainException($"Cannot {operation} an appointment in status {Status}.");
    }
}
