using System.Security.Claims;
using PeluAR.Application.Common;

namespace PeluAR.Api.Infrastructure;

public sealed class HttpCurrentTenant(IHttpContextAccessor accessor) : ICurrentTenant
{
    public Guid TenantId
    {
        get
        {
            var value = accessor.HttpContext?.User.FindFirstValue("tenant_id");
            if (!Guid.TryParse(value, out var tenantId))
                throw new UnauthorizedAccessException("Tenant claim is missing.");

            return tenantId;
        }
    }
}
