using FreeSql;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Interfaces.Repositories;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class PermissionRepository : BaseRepository<Permission>, IPermissionRepository
{
    public PermissionRepository(IFreeSql db) : base(db) { }

    public Task<Permission?> FindByIdAsync(long id) =>
        Db.Select<Permission>().Where(p => p.Id == id).FirstAsync();

    public Task<Permission?> FindByCodeAsync(string code) =>
        Db.Select<Permission>().Where(p => p.Code == code).FirstAsync();

    public async Task<(List<Permission> Items, long Total)> ListAsync(
        int page, int pageSize, string? keyword = null, long? applicationId = null)
    {
        var q = Db.Select<Permission>();
        if (!string.IsNullOrWhiteSpace(keyword))
            q = q.Where(p => p.Resource.Contains(keyword) || p.Action.Contains(keyword) || p.Code.Contains(keyword));
        if (applicationId.HasValue)
            q = q.Where(p => p.ApplicationId == applicationId.Value);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(p => p.CreatedAt).Page(page, pageSize).ToListAsync();
        return (items, total);
    }

    public async Task<Permission> CreateAsync(Permission permission)
    {
        PrepareInsert(permission);
        await Db.Insert(permission).ExecuteAffrowsAsync();
        return permission;
    }

    public Task UpdateAsync(Permission permission) =>
        Db.Update<Permission>().SetSource(permission).ExecuteAffrowsAsync();

    public Task DeleteAsync(long id) =>
        Db.Delete<Permission>().Where(p => p.Id == id).ExecuteAffrowsAsync();

    public Task<bool> ExistsCodeAsync(string code, long? excludeId = null) =>
        Db.Select<Permission>()
          .Where(p => p.Code == code && (excludeId == null || p.Id != excludeId))
          .AnyAsync();

    public Task<List<Permission>> ListByUserAsync(long userId) =>
        Db.Select<Permission, UserPermission>()
          .InnerJoin((p, up) => p.Id == up.PermissionId)
          .Where((p, up) => up.UserId == userId)
          .ToListAsync((p, up) => p);

    public Task<List<Permission>> ListByRoleAsync(long roleId) =>
        Db.Select<Permission, RolePermission>()
          .InnerJoin((p, rp) => p.Id == rp.PermissionId)
          .Where((p, rp) => rp.RoleId == roleId)
          .ToListAsync((p, rp) => p);
}
