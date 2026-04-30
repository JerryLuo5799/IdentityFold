using System.Security.Claims;

namespace IdentityFold.Application.Common.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(Guid userId, string username, string email, IList<string> roles);
    ClaimsPrincipal? ValidateToken(string token);
}
