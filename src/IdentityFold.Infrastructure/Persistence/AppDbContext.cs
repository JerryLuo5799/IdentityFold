using FreeSql;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Infrastructure.Persistence;

public class AppDbContext
{
    private readonly IFreeSql _freeSql;

    public AppDbContext(IFreeSql freeSql)
    {
        _freeSql = freeSql;
    }

    public IFreeSql FreeSql => _freeSql;

    public ISelect<User> Users => _freeSql.Select<User>();
    public ISelect<Role> Roles => _freeSql.Select<Role>();
    public ISelect<Permission> Permissions => _freeSql.Select<Permission>();
    public ISelect<OidcClient> OidcClients => _freeSql.Select<OidcClient>();
    public ISelect<Department> Departments => _freeSql.Select<Department>();
}
