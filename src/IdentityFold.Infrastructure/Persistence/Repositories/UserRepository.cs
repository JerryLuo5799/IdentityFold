using FreeSql;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Enums;
using IdentityFold.Core.Interfaces.Repositories;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(IFreeSql db) : base(db) { }

    public Task<User?> FindByIdAsync(long id) =>
        Db.Select<User>().Where(u => u.Id == id).FirstAsync();

    public Task<User?> FindByUsernameAsync(string username) =>
        Db.Select<User>().Where(u => u.Username == username).FirstAsync();

    public Task<User?> FindByEmailAsync(string email) =>
        Db.Select<User>().Where(u => u.Email == email).FirstAsync();

    public async Task<(List<User> Items, long Total)> ListAsync(
        int page, int pageSize, string? keyword = null)
    {
        var q = Db.Select<User>();
        if (!string.IsNullOrWhiteSpace(keyword))
            q = q.Where(u => u.Username.Contains(keyword) || u.Email.Contains(keyword));

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(u => u.CreatedAt).Page(page, pageSize).ToListAsync();
        return (items, total);
    }

    public async Task<User> CreateAsync(User user)
    {
        PrepareInsert(user);
        user.UpdatedAt = user.CreatedAt;
        await Db.Insert(user).ExecuteAffrowsAsync();
        return user;
    }

    public Task UpdateAsync(User user)
    {
        user.UpdatedAt = DateTime.UtcNow;
        return Db.Update<User>().SetSource(user).ExecuteAffrowsAsync();
    }

    public Task<bool> ExistsUsernameAsync(string username, long? excludeId = null) =>
        Db.Select<User>()
          .Where(u => u.Username == username && (excludeId == null || u.Id != excludeId))
          .AnyAsync();

    public Task<bool> ExistsEmailAsync(string email, long? excludeId = null) =>
        Db.Select<User>()
          .Where(u => u.Email == email && (excludeId == null || u.Id != excludeId))
          .AnyAsync();

    public async Task<User?> IncrementFailedLoginAsync(long userId)
    {
        await Db.Update<User>().Where(u => u.Id == userId)
            .Set(u => u.FailedLoginCount + 1)
            .ExecuteAffrowsAsync();
        return await Db.Select<User>().Where(u => u.Id == userId).FirstAsync();
    }

    public Task ResetFailedLoginAsync(long userId) =>
        Db.Update<User>().Where(u => u.Id == userId)
          .Set(u => u.FailedLoginCount, 0)
          .Set(u => u.LockoutUntil, (DateTime?)null)
          .Set(u => u.Status, UserStatus.Active)
          .ExecuteAffrowsAsync();
}
