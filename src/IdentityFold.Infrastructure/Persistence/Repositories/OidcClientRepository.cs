using FreeSql;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class OidcClientRepository : IOidcClientRepository
{
    private readonly IFreeSql _freeSql;

    public OidcClientRepository(IFreeSql freeSql)
    {
        _freeSql = freeSql;
    }

    public async Task<bool> ExistsByClientIdAsync(string clientId, CancellationToken ct = default)
    {
        return await _freeSql.Select<OidcClient>()
            .AnyAsync(c => c.ClientId == clientId, ct);
    }

    public async Task<Guid> InsertAsync(OidcClient client, CancellationToken ct = default)
    {
        await _freeSql.Insert(client).ExecuteAffrowsAsync(ct);
        return client.Id;
    }

    public async Task<OidcClient?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _freeSql.Select<OidcClient>()
            .Where(c => c.Id == id)
            .FirstAsync(ct);
    }

    public async Task<(List<OidcClient> Clients, int Total)> GetPagedAsync(int page, int pageSize, string? keyword, CancellationToken ct = default)
    {
        var query = _freeSql.Select<OidcClient>();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(c =>
                c.Name.Contains(keyword) ||
                c.ClientId.Contains(keyword));
        }

        var total = (int)await query.CountAsync(ct);

        var clients = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (clients, total);
    }
}
