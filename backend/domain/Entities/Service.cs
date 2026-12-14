namespace PeluAR.Domain.Entities;

public sealed class Service
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid BranchId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public int DurationMinutes { get; private set; }
    public int BufferMinutes { get; private set; }
    public decimal Price { get; private set; }
    public bool IsActive { get; private set; } = true;
    public string? PhotoUrl { get; private set; }

    public Service(Guid branchId, string name, int durationMinutes, int bufferMinutes, decimal price)
    {
        BranchId = Guard.NotEmpty(branchId, nameof(branchId));
        SetDetails(name, durationMinutes, bufferMinutes, price);
    }

    public void UpdateDetails(string name, int durationMinutes, int bufferMinutes, decimal price, bool isActive)
    {
        SetDetails(name, durationMinutes, bufferMinutes, price);
        IsActive = isActive;
    }

    public void SetPhotoUrl(string? photoUrl)
    {
        PhotoUrl = string.IsNullOrWhiteSpace(photoUrl) ? null : photoUrl.Trim();
    }

    private void SetDetails(string name, int durationMinutes, int bufferMinutes, decimal price)
    {
        Name = Guard.NotEmpty(name, nameof(name));
        DurationMinutes = Guard.Positive(durationMinutes, nameof(durationMinutes));
        if (bufferMinutes != 0 && bufferMinutes is (< 5 or > 10))
            throw new DomainException("BufferMinutes must be 0 or between 5 and 10.");
        BufferMinutes = bufferMinutes;
        Price = Guard.NotNegative(price, nameof(price));
    }
}
