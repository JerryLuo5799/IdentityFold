using IdentityFold.Core.Entities;

namespace IdentityFold.Core.Interfaces.Repositories;

public interface IUserPermissionRepository
{
    Task<List<UserPermission>> ListByUserAsync(long userId);
    Task<UserPermission> CreateAsync(UserPermission userPermission);
    Task DeleteAsync(long id);
    Task<bool> ExistsAsync(long userId, long permissionId, long? excludeId = null);
}
