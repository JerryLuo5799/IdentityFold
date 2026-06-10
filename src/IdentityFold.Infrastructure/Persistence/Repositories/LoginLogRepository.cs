using FreeSql;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Interfaces.Repositories;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class LoginLogRepository : ILoginLogRepository
{
    private readonly IFreeSql _db;
    public LoginLogRepository(IFreeSql db) => _db = db;

    public async Task CreateAsync(LoginLog log)
    {
        log.Id        = SnowflakeIdGenerator.NextId();
        log.CreatedAt = DateTime.UtcNow;
        await _db.Insert(log).ExecuteAffrowsAsync();
    }

    public async Task<(List<LoginLog> Items, long Total)> ListAsync(
        int page, int pageSize, long? userId = null)
    {
        var q = _db.Select<LoginLog>();
        if (userId.HasValue) q = q.Where(l => l.UserId == userId);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(l => l.CreatedAt).Page(page, pageSize).ToListAsync();
        return (items, total);
    }
}
