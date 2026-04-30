using IdentityFold.Domain.Entities;

namespace IdentityFold.Application.Common.Interfaces;

public interface ILoginLogRepository
{
    Task CreateAsync(LoginLog log, CancellationToken ct = default);
    Task<(List<LoginLog> Logs, int Total)> GetPagedAsync(int page, int pageSize, Guid? userId = null, CancellationToken ct = default);
    Task<int> GetFailedLoginCountAsync(string email, TimeSpan timeWindow, CancellationToken ct = default);
}
