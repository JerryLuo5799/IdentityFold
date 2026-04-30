using FreeSql;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class LoginLogRepository : ILoginLogRepository
{
    private readonly IFreeSql _freeSql;

    public LoginLogRepository(IFreeSql freeSql)
    {
        _freeSql = freeSql;
    }

    public async Task CreateAsync(LoginLog log, CancellationToken ct = default)
    {
        await _freeSql.Insert(log).ExecuteAffrowsAsync(ct);
    }

    public async Task<(List<LoginLog> Logs, int Total)> GetPagedAsync(int page, int pageSize, Guid? userId = null, CancellationToken ct = default)
    {
        var query = _freeSql.Select<LoginLog>();

        if (userId.HasValue)
            query = query.Where(l => l.UserId == userId.Value);

        var total = (int)await query.CountAsync(ct);

        var logs = await query
            .OrderByDescending(l => l.LoginTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (logs, total);
    }

    public async Task<int> GetFailedLoginCountAsync(string email, TimeSpan timeWindow, CancellationToken ct = default)
    {
        var cutoff = DateTime.UtcNow - timeWindow;
        return (int)await _freeSql.Select<LoginLog>()
            .Where(l => l.Email == email && !l.IsSuccess && l.LoginTime >= cutoff)
            .CountAsync(ct);
    }
}
