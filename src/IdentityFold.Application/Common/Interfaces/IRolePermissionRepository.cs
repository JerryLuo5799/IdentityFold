using IdentityFold.Domain.Entities;

namespace IdentityFold.Application.Common.Interfaces;

public interface IUserRoleRepository
{
    Task<UserRole> CreateAsync(UserRole userRole, CancellationToken ct = default);
    Task DeleteAsync(Guid userId, Guid roleId, CancellationToken ct = default);
    Task<List<UserRole>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<List<UserRole>> GetByRoleIdAsync(Guid roleId, CancellationToken ct = default);
}

public interface IRolePermissionRepository
{
    Task<RolePermission> CreateAsync(RolePermission rolePermission, CancellationToken ct = default);
    Task DeleteAsync(Guid roleId, Guid permissionId, CancellationToken ct = default);
    Task<List<RolePermission>> GetByRoleIdAsync(Guid roleId, CancellationToken ct = default);
}

public interface IPermissionRepository
{
    Task<Permission> CreateAsync(Permission permission, CancellationToken ct = default);
    Task<Permission?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Permission>> GetAllAsync(CancellationToken ct = default);
    Task<List<Permission>> GetByApplicationIdAsync(Guid applicationId, CancellationToken ct = default);
}
