namespace PeluAR.Application.Common;

public interface ICurrentTenant
{
    Guid TenantId { get; }
}
