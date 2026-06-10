using FreeSql;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Interfaces.Repositories;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class UserRoleRepository : BaseRepository<UserRole>, IUserRoleRepository
{
    public UserRoleRepository(IFreeSql db) : base(db) { }

    public Task<UserRole?> FindByIdAsync(long id) =>
        Db.Select<UserRole>().Where(ur => ur.Id == id).FirstAsync();

    public async Task<(List<UserRole> Items, long Total)> ListAsync(
        int page, int pageSize, long? userId = null, long? roleId = null)
    {
        var q = Db.Select<UserRole>();
        if (userId.HasValue)
            q = q.Where(ur => ur.UserId == userId.Value);
        if (roleId.HasValue)
            q = q.Where(ur => ur.RoleId == roleId.Value);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(ur => ur.CreatedAt).Page(page, pageSize).ToListAsync();
        return (items, total);
    }

    public async Task<UserRole> CreateAsync(UserRole userRole)
    {
        PrepareInsert(userRole);
        await Db.Insert(userRole).ExecuteAffrowsAsync();
        return userRole;
    }

    public Task UpdateAsync(UserRole userRole) =>
        Db.Update<UserRole>().SetSource(userRole).ExecuteAffrowsAsync();

    public Task DeleteAsync(long id) =>
        Db.Delete<UserRole>().Where(ur => ur.Id == id).ExecuteAffrowsAsync();

    public Task DeleteByUserAndRoleAsync(long userId, long roleId) =>
        Db.Delete<UserRole>().Where(ur => ur.UserId == userId && ur.RoleId == roleId).ExecuteAffrowsAsync();

    public Task<List<UserRole>> ListByUserAsync(long userId) =>
        Db.Select<UserRole>().Where(ur => ur.UserId == userId).ToListAsync();

    public Task<List<UserRole>> ListByRoleAsync(long roleId) =>
        Db.Select<UserRole>().Where(ur => ur.RoleId == roleId).ToListAsync();

    public Task<bool> ExistsAsync(long userId, long roleId, long? excludeId = null) =>
        Db.Select<UserRole>()
          .Where(ur => ur.UserId == userId && ur.RoleId == roleId && (excludeId == null || ur.Id != excludeId))
          .AnyAsync();
}
