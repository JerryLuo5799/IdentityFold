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
            IUserRepository userRepo) =>
        {
            var user = await userRepo.FindByIdAsync(userId);
            if (user is null) return Results.NotFound();
            return Results.Ok(new
            {
                user.Id,
                user.Username,
                user.Email,
                user.PhoneNumber,
                user.EmployeeId,
                user.Status
            });
        });

        group.MapGet("/{userId:long}/roles", async (
            long userId,
            IRoleRepository roleRepo) =>
        {
            var roles = await roleRepo.ListByUserAsync(userId);
            return Results.Ok(roles.Select(r => new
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
