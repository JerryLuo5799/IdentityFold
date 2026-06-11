using FreeSql;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Interfaces.Repositories;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class UserExternalLoginRepository : IUserExternalLoginRepository
{
    private readonly IFreeSql _fsql;

    public UserExternalLoginRepository(IFreeSql fsql)
    {
        _fsql = fsql;
    }

    public Task<UserExternalLogin?> FindAsync(string provider, string providerUserId)
    {
        return _fsql.Select<UserExternalLogin>()
            .Where(x => x.Provider == provider && x.ProviderUserId == providerUserId)
            .FirstAsync();
    }

    public Task<IReadOnlyList<UserExternalLogin>> GetByUserAsync(long userId)
    {
        return _fsql.Select<UserExternalLogin>()
            .Where(x => x.UserId == userId)
            .ToListAsync()
            .ContinueWith(t => (IReadOnlyList<UserExternalLogin>)t.Result);
    }

    public async Task<UserExternalLogin> CreateAsync(UserExternalLogin login)
    {
        login.Id = SnowflakeIdGenerator.NextId();
        login.CreatedAt = DateTime.UtcNow;
        login.UpdatedAt = DateTime.UtcNow;
        await _fsql.Insert(login).ExecuteAffrowsAsync();
        return login;
    }

    public Task DeleteAsync(long id)
    {
        return _fsql.Delete<UserExternalLogin>().Where(x => x.Id == id).ExecuteAffrowsAsync();
    }
}
