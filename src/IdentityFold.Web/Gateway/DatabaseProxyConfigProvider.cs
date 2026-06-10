using IdentityFold.Core.Interfaces.Repositories;
using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.LoadBalancing;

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

        var yarpRoutes = new List<RouteConfig>();
        var yarpClusters = new List<ClusterConfig>();

        foreach (var route in routes)
        {
            var routeDests = destinations.Where(d => d.RouteId == route.Id).ToList();
            if (routeDests.Count == 0) continue;

            var transforms = new List<Dictionary<string, string>>();
            if (!string.IsNullOrEmpty(route.TransformPathPrefix))
            {
                transforms.Add(new Dictionary<string, string>
                {
                    ["PathRemovePrefix"] = route.TransformPathPrefix
                });
            }

            string[]? methods = string.IsNullOrEmpty(route.MatchMethods)
                ? null
                : route.MatchMethods.Split(',', StringSplitOptions.RemoveEmptyEntries);

            yarpRoutes.Add(new RouteConfig
            {
                RouteId = route.RouteId,
                ClusterId = route.RouteId,
                Match = new RouteMatch
                {
                    Path = route.MatchPath,
                    Methods = methods
                },
                Transforms = transforms,
                Order = route.Order
            });

            var clusterDests = new Dictionary<string, DestinationConfig>();
            foreach (var dest in routeDests)
            {
                clusterDests[dest.DestinationId] = new DestinationConfig
                {
                    Address = dest.Address
                };
            }

            yarpClusters.Add(new ClusterConfig
            {
                ClusterId = route.RouteId,
                LoadBalancingPolicy = LoadBalancingPolicies.RoundRobin,
                Destinations = clusterDests
            });
        }

        var oldConfig = _config;
        _config = new GatewayConfig(yarpRoutes, yarpClusters);
        oldConfig.SignalChange();
    }
}
