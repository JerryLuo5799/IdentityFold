using FluentAssertions;
using IdentityFold.Core.Entities;
using IdentityFold.Web.Gateway;
using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.LoadBalancing;

namespace IdentityFold.Core.Tests.Gateway;

public class GatewayConfigMapperTests
{
    [Fact]
    public void Map_WithEmptyInput_ReturnsEmptyLists()
    {
        var (routes, clusters) = GatewayConfigMapper.Map(
            Array.Empty<GatewayRoute>(),
            Array.Empty<GatewayDestination>());

        routes.Should().BeEmpty();
        clusters.Should().BeEmpty();
    }

    [Fact]
    public void Map_WithSingleRouteAndDestination_ReturnsOneRouteAndOneCluster()
    {
        var route = new GatewayRoute
        {
            Id = 1,
            RouteId = "orders-route",
            MatchPath = "/api/orders/{**catch-all}",
            Order = 10,
            Enabled = true
        };

        var dest = new GatewayDestination
        {
            RouteId = 1,
            DestinationId = "dest-0",
            Address = "http://localhost:5003",
            Enabled = true
        };

        var (routes, clusters) = GatewayConfigMapper.Map(
            new[] { route },
            new[] { dest });

        routes.Should().HaveCount(1);
        routes[0].RouteId.Should().Be("orders-route");
        routes[0].ClusterId.Should().Be("orders-route");
        routes[0].Match.Path.Should().Be("/api/orders/{**catch-all}");
        routes[0].Order.Should().Be(10);

        clusters.Should().HaveCount(1);
        clusters[0].ClusterId.Should().Be("orders-route");
        clusters[0].LoadBalancingPolicy.Should().Be(LoadBalancingPolicies.RoundRobin);
        clusters[0].Destinations.Should().ContainKey("dest-0");
        clusters[0].Destinations["dest-0"].Address.Should().Be("http://localhost:5003");
    }

    [Fact]
    public void Map_WithPathPrefixTransform_AddsTransform()
    {
        var route = new GatewayRoute
        {
            Id = 1,
            RouteId = "test-route",
            MatchPath = "/api/test/**",
            TransformPathPrefix = "/api/test",
            Enabled = true
        };

        var dest = new GatewayDestination
        {
            RouteId = 1,
            DestinationId = "d1",
            Address = "http://localhost:5005",
            Enabled = true
        };

        var (routes, _) = GatewayConfigMapper.Map(new[] { route }, new[] { dest });

        routes[0].Transforms.Should().HaveCount(1);
        routes[0].Transforms![0].Should().ContainKey("PathRemovePrefix");
        routes[0].Transforms![0]["PathRemovePrefix"].Should().Be("/api/test");
    }

    [Fact]
    public void Map_WithMatchMethods_ParsesMethods()
    {
        var route = new GatewayRoute
        {
            Id = 1,
            RouteId = "method-route",
            MatchPath = "/api/items",
            MatchMethods = "GET,POST",
            Enabled = true
        };

        var dest = new GatewayDestination
        {
            RouteId = 1,
            DestinationId = "d1",
            Address = "http://localhost:5006",
            Enabled = true
        };

        var (routes, _) = GatewayConfigMapper.Map(new[] { route }, new[] { dest });

        routes[0].Match.Methods.Should().BeEquivalentTo(new[] { "GET", "POST" });
    }

    [Fact]
    public void Map_SkipsRoutesWithoutDestinations()
    {
        var route = new GatewayRoute
        {
            Id = 1,
            RouteId = "no-dest",
            MatchPath = "/api/empty",
            Enabled = true
        };

        var (routes, clusters) = GatewayConfigMapper.Map(new[] { route }, Array.Empty<GatewayDestination>());

        routes.Should().BeEmpty();
        clusters.Should().BeEmpty();
    }

    [Fact]
    public void Map_WithMultipleDestinations_CreatesClusterWithMultipleDestinations()
    {
        var route = new GatewayRoute
        {
            Id = 1,
            RouteId = "multi-route",
            MatchPath = "/api/multi/**",
            Enabled = true
        };

        var dests = new[]
        {
            new GatewayDestination { RouteId = 1, DestinationId = "d1", Address = "http://localhost:5001", Enabled = true },
            new GatewayDestination { RouteId = 1, DestinationId = "d2", Address = "http://localhost:5002", Enabled = true }
        };

        var (_, clusters) = GatewayConfigMapper.Map(new[] { route }, dests);

        clusters[0].Destinations.Should().HaveCount(2);
        clusters[0].Destinations.Should().ContainKey("d1");
        clusters[0].Destinations.Should().ContainKey("d2");
    }
}
