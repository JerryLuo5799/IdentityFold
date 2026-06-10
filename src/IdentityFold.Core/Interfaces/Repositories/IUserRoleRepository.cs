using IdentityFold.Core.Entities;

namespace IdentityFold.Core.Interfaces.Repositories;

public interface IUserRoleRepository
{
    Task<List<UserRole>> ListByUserAsync(long userId);
    Task<List<UserRole>> ListByRoleAsync(long roleId);
    Task<UserRole> CreateAsync(UserRole userRole);
    Task DeleteAsync(long id);
    Task<bool> ExistsAsync(long userId, long roleId, long? excludeId = null);
}
