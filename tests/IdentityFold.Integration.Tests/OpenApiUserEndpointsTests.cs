using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Enums;
using IdentityFold.Core.Interfaces.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityFold.Integration.Tests;

public class OpenApiUserEndpointsTests : IClassFixture<OpenApiFactory>
{
    private readonly HttpClient _client;
    private readonly OpenApiFactory _factory;

    public OpenApiUserEndpointsTests(OpenApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(TestAuthHandler.SchemeName);
    }

    [Fact]
    public async Task GetUser_ReturnsUser_WhenExists()
    {
        using var scope = _factory.Services.CreateScope();
        var userRepo = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var appRepo = scope.ServiceProvider.GetRequiredService<IApplicationRepository>();

        var app = new Application
        {
            Name = "Test App",
            OpenIddictApplicationId = TestAuthHandler.DefaultClientId,
            Status = ApplicationStatus.Active
        };
        await appRepo.CreateAsync(app);

        var user = new User
        {
            Username = "apitest",
            Email = "api@test.com",
            PasswordHash = "hash",
            Status = UserStatus.Active
        };
        await userRepo.CreateAsync(user);

        var response = await _client.GetAsync($"/api/users/{user.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var json = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
        json!["username"]!.ToString().Should().Be("apitest");
    }

    [Fact]
    public async Task GetUser_Returns404_WhenNotExists()
    {
        using var scope = _factory.Services.CreateScope();
        var appRepo = scope.ServiceProvider.GetRequiredService<IApplicationRepository>();
        var app = new Application
        {
            Name = "Test App",
            OpenIddictApplicationId = TestAuthHandler.DefaultClientId,
            Status = ApplicationStatus.Active
        };
        await appRepo.CreateAsync(app);

        var response = await _client.GetAsync("/api/users/999999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetUserRoles_ReturnsRoles_WhenUserHasRoles()
    {
        using var scope = _factory.Services.CreateScope();
        var userRepo = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var roleRepo = scope.ServiceProvider.GetRequiredService<IRoleRepository>();
        var userRoleRepo = scope.ServiceProvider.GetRequiredService<IUserRoleRepository>();
        var appRepo = scope.ServiceProvider.GetRequiredService<IApplicationRepository>();

        var app = new Application
        {
            Name = "Test App",
            OpenIddictApplicationId = TestAuthHandler.DefaultClientId,
            Status = ApplicationStatus.Active
        };
        await appRepo.CreateAsync(app);

        var user = new User { Username = "roletest", Email = "role@test.com", PasswordHash = "hash", Status = UserStatus.Active };
        await userRepo.CreateAsync(user);

        var role = new Role { Name = "TestRole", Code = "test:role" };
        await roleRepo.CreateAsync(role);

        await userRoleRepo.CreateAsync(new UserRole { UserId = user.Id, RoleId = role.Id });

        var response = await _client.GetAsync($"/api/users/{user.Id}/roles");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var json = await response.Content.ReadFromJsonAsync<List<Dictionary<string, object>>>();
        json.Should().HaveCount(1);
    }
}
