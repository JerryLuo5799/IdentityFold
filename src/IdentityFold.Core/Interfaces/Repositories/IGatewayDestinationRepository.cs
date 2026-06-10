using IdentityFold.Core.Entities;

namespace IdentityFold.Core.Interfaces.Repositories;

public interface IGatewayDestinationRepository
{
    Task<GatewayDestination?> FindByIdAsync(long id);
    Task<List<GatewayDestination>> GetEnabledAsync();
    Task<List<GatewayDestination>> GetByRouteIdAsync(long routeId);
    Task<GatewayDestination> CreateAsync(GatewayDestination destination);
    Task UpdateAsync(GatewayDestination destination);
    Task DeleteAsync(long id);
    Task DeleteByRouteIdAsync(long routeId);
}
