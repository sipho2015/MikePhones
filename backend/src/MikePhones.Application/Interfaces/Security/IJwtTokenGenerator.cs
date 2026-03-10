using MikePhones.Domain.Entities;

namespace MikePhones.Application.Interfaces.Security;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
    DateTime GetExpiryUtc();
}
