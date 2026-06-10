using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Enums;
using IdentityFold.Core.Interfaces.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityFold.Integration.Tests;

public class OpenApiPermissionEndpointsTests : IClassFixture<OpenApiFactory>
{
    private readonly HttpClient _client;
    private readonly OpenApiFactory _factory;

    public OpenApiPermissionEndpointsTests(OpenApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(TestAuthHandler.SchemeName);
    }

    [Fact]
    public async Task GetUserPermissions_ReturnsPermissions_WhenUserHasPermissions()
    {
        using var scope = _factory.Services.CreateScope();
        var userRepo = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var permRepo = scope.ServiceProvider.GetRequiredService<IPermissionRepository>();
        var userRoleRepo = scope.ServiceProvider.GetRequiredService<IUserRoleRepository>();
        var roleRepo = scope.ServiceProvider.GetRequiredService<IRoleRepository>();
        var appRepo = scope.ServiceProvider.GetRequiredService<IApplicationRepository>();
        var db = scope.ServiceProvider.GetRequiredService<IFreeSql>();

        var app = new Application
        {
            Name = "Test App",
            OpenIddictApplicationId = TestAuthHandler.DefaultClientId,
            Status = ApplicationStatus.Active
        };
        await appRepo.CreateAsync(app);

        var user = new User { Username = "permtest", Email = "perm@test.com", PasswordHash = "hash", Status = UserStatus.Active };
        await userRepo.CreateAsync(user);

        var role = new Role { Name = "PermRole", Code = "perm:role" };
        await roleRepo.CreateAsync(role);

        var perm = new Permission { ApplicationId = app.Id, Resource = "Order", Action = "View", Code = "order:view" };
        await permRepo.CreateAsync(perm);

        await userRoleRepo.CreateAsync(new UserRole { UserId = user.Id, RoleId = role.Id });

        // Link role to permission
        await db.Insert(new RolePermission
        {
            RoleId = role.Id,
            PermissionId = perm.Id,
            CreatedAt = DateTime.UtcNow
        }).ExecuteAffrowsAsync();

        var response = await _client.GetAsync($"/api/users/{user.Id}/permissions");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var json = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
        json.Should().ContainKey("permissions");
    }
}
