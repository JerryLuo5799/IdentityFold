using IdentityFold.Core.Interfaces.Repositories;
using Yarp.ReverseProxy.Configuration;

namespace IdentityFold.Web.Gateway;

public class DatabaseProxyConfigProvider : IProxyConfigProvider
{
    private readonly IServiceScopeFactory _scopeFactory;
    private GatewayConfig _config;

    public DatabaseProxyConfigProvider(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
        _config = new GatewayConfig(Array.Empty<RouteConfig>(), Array.Empty<ClusterConfig>());
    }

    public IProxyConfig GetConfig() => _config;

    public async Task ReloadAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var routeRepo = scope.ServiceProvider.GetRequiredService<IGatewayRouteRepository>();
        var destRepo = scope.ServiceProvider.GetRequiredService<IGatewayDestinationRepository>();

        var routes = await routeRepo.GetEnabledAsync();
        var destinations = await destRepo.GetEnabledAsync();

        var (yarpRoutes, yarpClusters) = GatewayConfigMapper.Map(routes, destinations);
        var oldConfig = _config;
        _config = new GatewayConfig(yarpRoutes, yarpClusters);
        oldConfig.SignalChange();
    }
}
