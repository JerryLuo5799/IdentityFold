using System.Security.Claims;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Enums;
using IdentityFold.Core.Interfaces.Repositories;
using IdentityFold.Web.Session;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IdentityFold.Web.Pages;

public class LogoutModel : PageModel
{
    private readonly ILoginLogRepository _logRepo;
    private readonly ISessionStore _sessionStore;

    public LogoutModel(ILoginLogRepository logRepo, ISessionStore sessionStore)
    {
        _logRepo = logRepo;
        _sessionStore = sessionStore;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
        var sessionId = User.FindFirst("session_id")?.Value;

        if (!string.IsNullOrEmpty(sessionId))
        {
            await _sessionStore.DeleteAsync(sessionId);
        }

        await _logRepo.CreateAsync(new LoginLog
        {
            UserId = long.TryParse(userIdClaim, out var uid) ? uid : null,
            Username = username,
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            UserAgent = Request.Headers.UserAgent.ToString(),
            Status = LoginStatus.Success,
            FailureReason = "用户主动登出"
        });

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Redirect("/login");
    }
}
