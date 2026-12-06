namespace PeluAR.Domain.Entities;

public sealed class Branch
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid TenantId { get; private set; }
    public string Name { get; private set; }

    public Branch(Guid tenantId, string name)
    {
        TenantId = Guard.NotEmpty(tenantId, nameof(tenantId));
        Name = Guard.NotEmpty(name, nameof(name));
    }

    public void Rename(string name)
    {
        Name = Guard.NotEmpty(name, nameof(name));
    }
}
