namespace PeluAR.Domain.Entities;

public sealed class Schedule
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid BranchId { get; private set; }
    public Guid? ProfessionalId { get; private set; }
    public DayOfWeek DayOfWeek { get; private set; }
    public TimeOnly StartTime { get; private set; }
    public TimeOnly EndTime { get; private set; }

    public Schedule(Guid branchId, Guid? professionalId, DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime)
    {
        BranchId = Guard.NotEmpty(branchId, nameof(branchId));
        if (professionalId == Guid.Empty) throw new DomainException("ProfessionalId cannot be empty.");
        ProfessionalId = professionalId;
        if (!Enum.IsDefined(dayOfWeek)) throw new DomainException("DayOfWeek is invalid.");
        DayOfWeek = dayOfWeek;
        if (startTime >= endTime) throw new DomainException("StartTime must be before EndTime.");
        StartTime = startTime;
        EndTime = endTime;
    }
}
