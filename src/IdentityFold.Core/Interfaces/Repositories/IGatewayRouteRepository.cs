using IdentityFold.Core.Entities;

namespace IdentityFold.Core.Interfaces.Repositories;

public interface IGatewayRouteRepository
{
    Task<GatewayRoute?> FindByIdAsync(long id);
    Task<List<GatewayRoute>> GetEnabledAsync();
    Task<(List<GatewayRoute> Items, long Total)> ListAsync(int page, int pageSize, string? keyword = null);
    Task<GatewayRoute> CreateAsync(GatewayRoute route);
    Task UpdateAsync(GatewayRoute route);
    Task DeleteAsync(long id);
}
