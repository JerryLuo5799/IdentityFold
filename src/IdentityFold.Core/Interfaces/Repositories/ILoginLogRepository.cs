using IdentityFold.Core.Entities;

namespace IdentityFold.Core.Interfaces.Repositories;

public interface ILoginLogRepository
{
    Task CreateAsync(LoginLog log);
    Task<(List<LoginLog> Items, long Total)> ListAsync(int page, int pageSize, long? userId = null);
}
