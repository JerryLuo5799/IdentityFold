using FreeSql;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IFreeSql _freeSql;

    public UserRepository(IFreeSql freeSql)
    {
        _freeSql = freeSql;
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default)
    {
        return await _freeSql.Select<User>()
            .AnyAsync(u => u.Email == email, ct);
    }

    public async Task<Guid> InsertAsync(User user, CancellationToken ct = default)
    {
        await _freeSql.Insert(user).ExecuteAffrowsAsync(ct);
        return user.Id;
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _freeSql.Select<User>()
            .Where(u => u.Id == id)
            .FirstAsync(ct);
    }

    public async Task<(List<User> Users, int Total)> GetPagedAsync(int page, int pageSize, string? keyword, CancellationToken ct = default)
    {
        var query = _freeSql.Select<User>();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(u =>
                u.Username.Contains(keyword) ||
                u.Email.Contains(keyword));
        }

        var total = (int)await query.CountAsync(ct);

        var users = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (users, total);
    }

    public async Task UpdateAsync(User user, CancellationToken ct = default)
    {
        await _freeSql.Update<User>(user.Id).SetSource(user).ExecuteAffrowsAsync(ct);
    }
}
