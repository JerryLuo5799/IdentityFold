using IdentityFold.Core.Entities;

namespace IdentityFold.Core.Interfaces.Repositories;

public interface IPermissionRepository
{
    Task<Permission?> FindByIdAsync(long id);
    Task<Permission?> FindByCodeAsync(string code);
    Task<(List<Permission> Items, long Total)> ListAsync(int page, int pageSize, string? keyword = null, long? applicationId = null);
    Task<Permission> CreateAsync(Permission permission);
    Task UpdateAsync(Permission permission);
    Task DeleteAsync(long id);
    Task<bool> ExistsCodeAsync(string code, long? excludeId = null);
    Task<List<Permission>> ListByUserAsync(long userId);
    Task<List<Permission>> ListByRoleAsync(long roleId);
}
