namespace PeluAR.Domain.Entities;

public sealed class TimeOff
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid BranchId { get; private set; }
    public Guid? ProfessionalId { get; private set; }
    public DateTimeOffset StartAt { get; private set; }
    public DateTimeOffset EndAt { get; private set; }
    public string? Reason { get; private set; }

    public TimeOff(Guid branchId, Guid? professionalId, DateTimeOffset startAt, DateTimeOffset endAt, string? reason = null)
    {
        BranchId = Guard.NotEmpty(branchId, nameof(branchId));
        if (professionalId == Guid.Empty) throw new DomainException("ProfessionalId cannot be empty.");
        ProfessionalId = professionalId;
        if (startAt >= endAt) throw new DomainException("StartAt must be before EndAt.");
        StartAt = startAt.ToUniversalTime();
        EndAt = endAt.ToUniversalTime();
        Reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
    }
}
