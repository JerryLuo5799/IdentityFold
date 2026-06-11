using System.Security.Claims;

namespace IdentityFold.Web.Gateway;

public class GatewayUserContextMiddleware
{
    private readonly RequestDelegate _next;

    public GatewayUserContextMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = context.User.FindFirst(ClaimTypes.Name)?.Value;
            var email = context.User.FindFirst(ClaimTypes.Email)?.Value;

            if (userId is not null)
                context.Request.Headers["X-User-Id"] = userId;
            if (userName is not null)
                context.Request.Headers["X-User-Name"] = userName;
            if (email is not null)
                context.Request.Headers["X-User-Email"] = email;
        }

        await _next(context);
    }
}
