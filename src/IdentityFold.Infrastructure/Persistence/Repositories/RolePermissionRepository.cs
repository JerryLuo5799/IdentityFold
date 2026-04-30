using FreeSql;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class UserRoleRepository : IUserRoleRepository
{
    private readonly IFreeSql _freeSql;

    public UserRoleRepository(IFreeSql freeSql)
    {
        _freeSql = freeSql;
    }

    public async Task<UserRole> CreateAsync(UserRole userRole, CancellationToken ct = default)
    {
        await _freeSql.Insert(userRole).ExecuteAffrowsAsync(ct);
        return userRole;
    }

    public async Task DeleteAsync(Guid userId, Guid roleId, CancellationToken ct = default)
    {
        await _freeSql.Delete<UserRole>()
            .Where(ur => ur.UserId == userId && ur.RoleId == roleId)
            .ExecuteAffrowsAsync(ct);
    }

    public async Task<List<UserRole>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        return await _freeSql.Select<UserRole>()
            .Where(ur => ur.UserId == userId)
            .ToListAsync(ct);
    }

    public async Task<List<UserRole>> GetByRoleIdAsync(Guid roleId, CancellationToken ct = default)
    {
        return await _freeSql.Select<UserRole>()
            .Where(ur => ur.RoleId == roleId)
            .ToListAsync(ct);
    }
}

public class RolePermissionRepository : IRolePermissionRepository
{
    private readonly IFreeSql _freeSql;

    public RolePermissionRepository(IFreeSql freeSql)
    {
        _freeSql = freeSql;
    }

    public async Task<RolePermission> CreateAsync(RolePermission rolePermission, CancellationToken ct = default)
    {
        await _freeSql.Insert(rolePermission).ExecuteAffrowsAsync(ct);
        return rolePermission;
    }

    public async Task DeleteAsync(Guid roleId, Guid permissionId, CancellationToken ct = default)
    {
        await _freeSql.Delete<RolePermission>()
            .Where(rp => rp.RoleId == roleId && rp.PermissionId == permissionId)
            .ExecuteAffrowsAsync(ct);
    }

    public async Task<List<RolePermission>> GetByRoleIdAsync(Guid roleId, CancellationToken ct = default)
    {
        return await _freeSql.Select<RolePermission>()
            .Where(rp => rp.RoleId == roleId)
            .ToListAsync(ct);
    }
}

public class PermissionRepository : IPermissionRepository
{
    private readonly IFreeSql _freeSql;

    public PermissionRepository(IFreeSql freeSql)
    {
        _freeSql = freeSql;
    }

    public async Task<Permission> CreateAsync(Permission permission, CancellationToken ct = default)
    {
        await _freeSql.Insert(permission).ExecuteAffrowsAsync(ct);
        return permission;
    }

    public async Task<Permission?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _freeSql.Select<Permission>()
            .Where(p => p.Id == id)
            .FirstAsync(ct);
    }

    public async Task<List<Permission>> GetAllAsync(CancellationToken ct = default)
    {
        return await _freeSql.Select<Permission>()
            .ToListAsync(ct);
    }

    public async Task<List<Permission>> GetByApplicationIdAsync(Guid applicationId, CancellationToken ct = default)
    {
        return await _freeSql.Select<Permission>()
            .Where(p => p.ApplicationId == applicationId)
            .ToListAsync(ct);
    }
}
