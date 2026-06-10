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
            IPermissionService permService) =>
        {
            var codes = await permService.GetUserPermissionCodesAsync(userId);
            return Results.Ok(new { userId, permissions = codes });
        });

        return app;
    }
}
