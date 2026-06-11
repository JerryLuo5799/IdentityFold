using Microsoft.Extensions.Primitives;
using Yarp.ReverseProxy.Configuration;

namespace IdentityFold.Web.Gateway;

public class GatewayConfig : IProxyConfig
{
    private readonly CancellationTokenSource _cts = new();

    public IReadOnlyList<RouteConfig> Routes { get; }
    public IReadOnlyList<ClusterConfig> Clusters { get; }
    public IChangeToken ChangeToken => new CancellationChangeToken(_cts.Token);

    public GatewayConfig(IReadOnlyList<RouteConfig> routes, IReadOnlyList<ClusterConfig> clusters)
    {
        Routes = routes;
        Clusters = clusters;
    }

    public void SignalChange() => _cts.Cancel();
}
