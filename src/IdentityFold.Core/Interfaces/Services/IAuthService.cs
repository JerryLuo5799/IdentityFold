using IdentityFold.Core.Entities;

namespace IdentityFold.Core.Interfaces.Services;

public interface IAuthService
{
    Task<User?> ValidateCredentialsAsync(string username, string password);
    string HashPassword(string password);
}
