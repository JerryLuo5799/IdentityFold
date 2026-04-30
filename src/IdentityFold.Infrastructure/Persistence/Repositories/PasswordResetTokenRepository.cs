using FreeSql;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class PasswordResetTokenRepository : IPasswordResetTokenRepository
{
    private readonly IFreeSql _freeSql;

    public PasswordResetTokenRepository(IFreeSql freeSql)
    {
        _freeSql = freeSql;
    }

    public async Task CreateAsync(PasswordResetToken token, CancellationToken ct = default)
    {
        await _freeSql.Insert(token).ExecuteAffrowsAsync(ct);
    }

    public async Task<PasswordResetToken?> GetByTokenAsync(string token, CancellationToken ct = default)
    {
        return await _freeSql.Select<PasswordResetToken>()
            .Where(t => t.Token == token)
            .FirstAsync(ct);
    }

    public async Task UpdateAsync(PasswordResetToken token, CancellationToken ct = default)
    {
        await _freeSql.Update<PasswordResetToken>(token.Id).SetSource(token).ExecuteAffrowsAsync(ct);
    }
}
