using IdentityFold.Core.Entities;

namespace IdentityFold.Core.Interfaces.Repositories;

public interface IRoleRepository
{
    Task<Role?> FindByIdAsync(long id);
    Task<Role?> FindByCodeAsync(string code);
    Task<(List<Role> Items, long Total)> ListAsync(int page, int pageSize, string? keyword = null, long? applicationId = null);
    Task<Role> CreateAsync(Role role);
    Task UpdateAsync(Role role);
    Task DeleteAsync(long id);
    Task<bool> ExistsCodeAsync(string code, long? excludeId = null);
    Task<List<Role>> ListByUserAsync(long userId);
}
