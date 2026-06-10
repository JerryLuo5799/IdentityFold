using IdentityFold.Core.Entities;

namespace IdentityFold.Core.Interfaces.Repositories;

public interface IUserPermissionRepository
{
    Task<UserPermission?> FindByIdAsync(long id);
    Task<(List<UserPermission> Items, long Total)> ListAsync(int page, int pageSize, long? userId = null, long? permissionId = null);
    Task<UserPermission> CreateAsync(UserPermission userPermission);
    Task UpdateAsync(UserPermission userPermission);
    Task DeleteAsync(long id);
    Task DeleteByUserAndPermissionAsync(long userId, long permissionId);
    Task<List<UserPermission>> ListByUserAsync(long userId);
    Task<bool> ExistsAsync(long userId, long permissionId, long? excludeId = null);
}
