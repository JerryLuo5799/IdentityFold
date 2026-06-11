using IdentityFold.Core.Entities;

namespace IdentityFold.Core.Interfaces.Repositories;

public interface IUserExternalLoginRepository
{
    Task<UserExternalLogin?> FindAsync(string provider, string providerUserId);
    Task<IReadOnlyList<UserExternalLogin>> GetByUserAsync(long userId);
    Task<UserExternalLogin> CreateAsync(UserExternalLogin login);
    Task DeleteAsync(long id);
}
