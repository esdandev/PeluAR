namespace PeluAR.Domain.Entities;

public sealed class Tenant
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; }

    public Tenant(string name)
    {
        Name = Guard.NotEmpty(name, nameof(name));
    }
}
