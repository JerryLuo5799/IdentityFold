using System.Security.Claims;
using IdentityFold.Core.Interfaces.Repositories;

namespace IdentityFold.OpenApi.Endpoints;

public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/users")
                       .RequireAuthorization();

        group.MapGet("/{userId:long}", async (
            long userId,
            ClaimsPrincipal user,
            IUserRepository userRepo,
            IApplicationRepository appRepo) =>
        {
            var clientId = user.GetAppId();
            if (string.IsNullOrEmpty(clientId))
                return Results.Unauthorized();

            var application = await appRepo.FindByOpenIddictIdAsync(clientId);
            if (application is null)
                return Results.Unauthorized();

            var foundUser = await userRepo.FindByIdAsync(userId);
            if (foundUser is null) return Results.NotFound();
            return Results.Ok(new
            {
                foundUser.Id,
                foundUser.Username,
                foundUser.Email,
                foundUser.PhoneNumber,
                foundUser.EmployeeId,
                foundUser.Status
            });
        });

        group.MapGet("/{userId:long}/roles", async (
            long userId,
            ClaimsPrincipal user,
            IRoleRepository roleRepo,
            IApplicationRepository appRepo) =>
        {
            var clientId = user.GetAppId();
            if (string.IsNullOrEmpty(clientId))
                return Results.Unauthorized();

            var application = await appRepo.FindByOpenIddictIdAsync(clientId);
            if (application is null)
                return Results.Unauthorized();

            var roles = await roleRepo.ListByUserAsync(userId);
            var filteredRoles = roles.Where(r =>
                r.ApplicationId is null || r.ApplicationId == application.Id);

            return Results.Ok(filteredRoles.Select(r => new
            {
                r.Id,
                r.Name,
                r.Code,
                r.ApplicationId
            }));
        });

        return app;
    }
}
