using FreeSql;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class UserMfaRepository : IUserMfaRepository
{
    private readonly IFreeSql _freeSql;

    public UserMfaRepository(IFreeSql freeSql)
    {
        _freeSql = freeSql;
    }

    public async Task<UserMfa?> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        return await _freeSql.Select<UserMfa>()
            .Where(m => m.UserId == userId)
            .FirstAsync(ct);
    }

    public async Task<UserMfa> CreateAsync(UserMfa userMfa, CancellationToken ct = default)
    {
        await _freeSql.Insert(userMfa).ExecuteAffrowsAsync(ct);
        return userMfa;
    }

    public async Task UpdateAsync(UserMfa userMfa, CancellationToken ct = default)
    {
        await _freeSql.Update<UserMfa>(userMfa.Id).SetSource(userMfa).ExecuteAffrowsAsync(ct);
    }
}
