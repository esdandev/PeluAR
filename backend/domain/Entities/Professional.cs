namespace PeluAR.Domain.Entities;

public sealed class Professional
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid BranchId { get; private set; }
    public string FullName { get; private set; }
    public bool IsActive { get; private set; } = true;
    public ICollection<Service> Services { get; } = new List<Service>();

    public Professional(Guid branchId, string fullName)
    {
        BranchId = Guard.NotEmpty(branchId, nameof(branchId));
        FullName = Guard.NotEmpty(fullName, nameof(fullName));
    }

    public void UpdateDetails(string fullName, bool isActive, IEnumerable<Service> services)
    {
        var name = Guard.NotEmpty(fullName, nameof(fullName));
        var items = NormalizeServices(services);

        FullName = name;
        IsActive = isActive;
        Services.Clear();
        foreach (var service in items) Services.Add(service);
    }

    public void SetServices(IEnumerable<Service> services)
    {
        var items = NormalizeServices(services);

        Services.Clear();
        foreach (var service in items) Services.Add(service);
    }

    private List<Service> NormalizeServices(IEnumerable<Service> services)
    {
        if (services is null) throw new DomainException("Services are required.");

        var items = services.DistinctBy(x => x.Id).ToList();
        if (items.Any(x => x.BranchId != BranchId))
            throw new DomainException("Services must belong to the professional's branch.");

        return items;
    }
}
