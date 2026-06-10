using FreeSql;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Interfaces.Repositories;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class UserPermissionRepository : BaseRepository<UserPermission>, IUserPermissionRepository
{
    public UserPermissionRepository(IFreeSql db) : base(db) { }

    public async Task CreateAsync(UserPermission userPermission)
    {
        PrepareInsert(userPermission);
        await Db.Insert(userPermission).ExecuteAffrowsAsync();
    }

    public Task DeleteAsync(long id) =>
        Db.Delete<UserPermission>().Where(up => up.Id == id).ExecuteAffrowsAsync();

    public Task<List<UserPermission>> ListByUserAsync(long userId) =>
        Db.Select<UserPermission>().Where(up => up.UserId == userId).ToListAsync();

    public Task<bool> ExistsAsync(long userId, long permissionId) =>
        Db.Select<UserPermission>()
          .Where(up => up.UserId == userId && up.PermissionId == permissionId)
          .AnyAsync();
}
