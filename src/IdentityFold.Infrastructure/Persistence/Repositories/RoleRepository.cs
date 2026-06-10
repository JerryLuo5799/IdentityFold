using FreeSql;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Interfaces.Repositories;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class RoleRepository : BaseRepository<Role>, IRoleRepository
{
    public RoleRepository(IFreeSql db) : base(db) { }

    public Task<Role?> FindByIdAsync(long id) =>
        Db.Select<Role>().Where(r => r.Id == id).FirstAsync();

    public Task<Role?> FindByCodeAsync(string code) =>
        Db.Select<Role>().Where(r => r.Code == code).FirstAsync();

    public async Task<(List<Role> Items, long Total)> ListAsync(
        int page, int pageSize, string? keyword = null, long? applicationId = null)
    {
        var q = Db.Select<Role>();
        if (!string.IsNullOrWhiteSpace(keyword))
            q = q.Where(r => r.Name.Contains(keyword) || r.Code.Contains(keyword));
        if (applicationId.HasValue)
            q = q.Where(r => r.ApplicationId == applicationId.Value);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(r => r.CreatedAt).Page(page, pageSize).ToListAsync();
        return (items, total);
    }

    public async Task<Role> CreateAsync(Role role)
    {
        PrepareInsert(role);
        await Db.Insert(role).ExecuteAffrowsAsync();
        return role;
    }

    public Task UpdateAsync(Role role) =>
        Db.Update<Role>().SetSource(role).ExecuteAffrowsAsync();

    public Task DeleteAsync(long id) =>
        Db.Delete<Role>().Where(r => r.Id == id).ExecuteAffrowsAsync();

    public Task<bool> ExistsCodeAsync(string code, long? excludeId = null) =>
        Db.Select<Role>()
          .Where(r => r.Code == code && (excludeId == null || r.Id != excludeId))
          .AnyAsync();

    public Task<List<Role>> ListByUserAsync(long userId) =>
        Db.Select<Role, UserRole>()
          .InnerJoin((r, ur) => r.Id == ur.RoleId)
          .Where((r, ur) => ur.UserId == userId)
          .ToListAsync((r, ur) => r);
}
