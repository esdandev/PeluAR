using PeluAR.Domain.Entities;

namespace PeluAR.Application.Auth;

public interface IJwtTokenService
{
    IssuedToken Issue(AdminUser admin);
}
