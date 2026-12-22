using System.Security.Claims;

namespace Noo.Api.Core.Security;

public interface IJwtService
{
    (string, DateTime) GenerateToken(IEnumerable<Claim> claims);
}
