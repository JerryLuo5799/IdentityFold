using System.Security.Claims;
using IdentityFold.Core.Interfaces.Repositories;
using IdentityFold.Core.Interfaces.Services;

namespace IdentityFold.OpenApi.Endpoints;

public static class PermissionEndpoints
{
    public static IEndpointRouteBuilder MapPermissionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/users")
                       .RequireAuthorization();

        group.MapGet("/{userId:long}/permissions", async (
            long userId,
            ClaimsPrincipal user,
            IPermissionService permService,
            IApplicationRepository appRepo) =>
        {
            var clientId = user.GetAppId();
            if (string.IsNullOrEmpty(clientId))
                return Results.Unauthorized();

            var application = await appRepo.FindByOpenIddictIdAsync(clientId);
            if (application is null)
                return Results.Unauthorized();

            var codes = await permService.GetUserPermissionCodesAsync(userId);
            return Results.Ok(new { userId, permissions = codes });
        });

        return app;
    }
}
