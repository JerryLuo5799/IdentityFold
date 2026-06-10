using IdentityFold.Core.Entities;

namespace IdentityFold.Core.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User?> FindByIdAsync(long id);
    Task<User?> FindByUsernameAsync(string username);
    Task<User?> FindByEmailAsync(string email);
    Task<(List<User> Items, long Total)> ListAsync(int page, int pageSize, string? keyword = null);
    Task<User> CreateAsync(User user);
    Task UpdateAsync(User user);
    Task<bool> ExistsUsernameAsync(string username, long? excludeId = null);
    Task<bool> ExistsEmailAsync(string email, long? excludeId = null);
    Task<User?> IncrementFailedLoginAsync(long userId);
    Task ResetFailedLoginAsync(long userId);
}
