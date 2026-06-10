using FreeSql;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Interfaces.Repositories;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class UserRoleRepository : BaseRepository<UserRole>, IUserRoleRepository
{
    public UserRoleRepository(IFreeSql db) : base(db) { }

    public async Task<UserRole> CreateAsync(UserRole userRole)
    {
        PrepareInsert(userRole);
        await Db.Insert(userRole).ExecuteAffrowsAsync();
        return userRole;
    }

    public Task DeleteAsync(long id) =>
        Db.Delete<UserRole>().Where(ur => ur.Id == id).ExecuteAffrowsAsync();

    public Task<List<UserRole>> ListByUserAsync(long userId) =>
        Db.Select<UserRole>().Where(ur => ur.UserId == userId).ToListAsync();

    public Task<List<UserRole>> ListByRoleAsync(long roleId) =>
        Db.Select<UserRole>().Where(ur => ur.RoleId == roleId).ToListAsync();

    public Task<bool> ExistsAsync(long userId, long roleId, long? excludeId = null) =>
        Db.Select<UserRole>()
          .Where(ur => ur.UserId == userId && ur.RoleId == roleId && (excludeId == null || ur.Id != excludeId))
          .AnyAsync();
}
