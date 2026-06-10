using FreeSql;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Interfaces.Repositories;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class UserPermissionRepository : BaseRepository<UserPermission>, IUserPermissionRepository
{
    public UserPermissionRepository(IFreeSql db) : base(db) { }

    public Task<UserPermission?> FindByIdAsync(long id) =>
        Db.Select<UserPermission>().Where(up => up.Id == id).FirstAsync();

    public async Task<(List<UserPermission> Items, long Total)> ListAsync(
        int page, int pageSize, long? userId = null, long? permissionId = null)
    {
        var q = Db.Select<UserPermission>();
        if (userId.HasValue)
            q = q.Where(up => up.UserId == userId.Value);
        if (permissionId.HasValue)
            q = q.Where(up => up.PermissionId == permissionId.Value);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(up => up.CreatedAt).Page(page, pageSize).ToListAsync();
        return (items, total);
    }

    public async Task<UserPermission> CreateAsync(UserPermission userPermission)
    {
        PrepareInsert(userPermission);
        await Db.Insert(userPermission).ExecuteAffrowsAsync();
        return userPermission;
    }

    public Task UpdateAsync(UserPermission userPermission) =>
        Db.Update<UserPermission>().SetSource(userPermission).ExecuteAffrowsAsync();

    public Task DeleteAsync(long id) =>
        Db.Delete<UserPermission>().Where(up => up.Id == id).ExecuteAffrowsAsync();

    public Task DeleteByUserAndPermissionAsync(long userId, long permissionId) =>
        Db.Delete<UserPermission>().Where(up => up.UserId == userId && up.PermissionId == permissionId).ExecuteAffrowsAsync();

    public Task<List<UserPermission>> ListByUserAsync(long userId) =>
        Db.Select<UserPermission>().Where(up => up.UserId == userId).ToListAsync();

    public Task<bool> ExistsAsync(long userId, long permissionId, long? excludeId = null) =>
        Db.Select<UserPermission>()
          .Where(up => up.UserId == userId && up.PermissionId == permissionId && (excludeId == null || up.Id != excludeId))
          .AnyAsync();
}
