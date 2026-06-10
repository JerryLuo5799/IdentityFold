using IdentityFold.Core.Entities;

namespace IdentityFold.Core.Interfaces.Repositories;

public interface IUserRoleRepository
{
    Task<UserRole?> FindByIdAsync(long id);
    Task<(List<UserRole> Items, long Total)> ListAsync(int page, int pageSize, long? userId = null, long? roleId = null);
    Task<UserRole> CreateAsync(UserRole userRole);
    Task UpdateAsync(UserRole userRole);
    Task DeleteAsync(long id);
    Task DeleteByUserAndRoleAsync(long userId, long roleId);
    Task<List<UserRole>> ListByUserAsync(long userId);
    Task<List<UserRole>> ListByRoleAsync(long roleId);
    Task<bool> ExistsAsync(long userId, long roleId, long? excludeId = null);
}
