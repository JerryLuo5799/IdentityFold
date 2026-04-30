using FreeSql;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly IFreeSql _freeSql;

    public RoleRepository(IFreeSql freeSql)
    {
        _freeSql = freeSql;
    }

    public async Task<bool> ExistsByCodeAsync(string code, CancellationToken ct = default)
    {
        return await _freeSql.Select<Role>()
            .AnyAsync(r => r.Code == code, ct);
    }

    public async Task<Guid> InsertAsync(Role role, CancellationToken ct = default)
    {
        await _freeSql.Insert(role).ExecuteAffrowsAsync(ct);
        return role.Id;
    }

    public async Task<Role?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _freeSql.Select<Role>()
            .Where(r => r.Id == id)
            .FirstAsync(ct);
    }

    public async Task<(List<Role> Roles, int Total)> GetPagedAsync(int page, int pageSize, string? keyword, CancellationToken ct = default)
    {
        var query = _freeSql.Select<Role>();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(r =>
                r.Name.Contains(keyword) ||
                r.Code.Contains(keyword));
        }

        var total = (int)await query.CountAsync(ct);

        var roles = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (roles, total);
    }
}
