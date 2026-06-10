using IdentityFold.Core.Entities;
using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.LoadBalancing;

namespace IdentityFold.Web.Gateway;

public static class GatewayConfigMapper
{
    public static (List<RouteConfig> Routes, List<ClusterConfig> Clusters) Map(
        IEnumerable<GatewayRoute> routes,
        IEnumerable<GatewayDestination> destinations)
    {
        var yarpRoutes = new List<RouteConfig>();
        var yarpClusters = new List<ClusterConfig>();

        foreach (var route in routes)
        {
            var routeDests = destinations.Where(d => d.RouteId == route.Id && d.Enabled).ToList();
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

        return (yarpRoutes, yarpClusters);
    }
}
