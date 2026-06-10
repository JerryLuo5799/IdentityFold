using System.Security.Claims;

namespace IdentityFold.OpenApi.Endpoints;

public static class OpenApiEndpointExtensions
{
    public static string? GetAppId(this ClaimsPrincipal user)
    {
        return user.FindFirst("client_id")?.Value;
    }
}
