using IdentityFold.Domain.Entities;

namespace IdentityFold.Application.Common.Interfaces;

public interface IOidcClientRepository
{
    Task<bool> ExistsByClientIdAsync(string clientId, CancellationToken ct = default);
    Task<Guid> InsertAsync(OidcClient client, CancellationToken ct = default);
    Task<OidcClient?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<(List<OidcClient> Clients, int Total)> GetPagedAsync(int page, int pageSize, string? keyword, CancellationToken ct = default);
}
