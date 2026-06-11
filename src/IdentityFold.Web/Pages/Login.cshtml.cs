using System.Security.Claims;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Enums;
using IdentityFold.Core.Interfaces.Repositories;
using IdentityFold.Core.Interfaces.Services;
using IdentityFold.Web.RateLimit;
using IdentityFold.Web.Session;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IdentityFold.Web.Pages;

public class LoginModel : PageModel
{
    private readonly IAuthService _auth;
    private readonly ILoginLogRepository _logRepo;
    private readonly ISessionStore _sessionStore;
    private readonly IRateLimiter _rateLimiter;

    public LoginModel(IAuthService auth, ILoginLogRepository logRepo, ISessionStore sessionStore, IRateLimiter rateLimiter)
    {
        _auth = auth;
        _logRepo = logRepo;
        _sessionStore = sessionStore;
        _rateLimiter = rateLimiter;
    }

    [BindProperty] public string Username { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
    public string ReturnUrl { get; set; } = "/";

    public void OnGet(string? returnUrl = null) => ReturnUrl = returnUrl ?? "/";

    public async Task<IActionResult> OnPostAsync(string password, string? returnUrl = null)
    {
        ReturnUrl = returnUrl ?? "/";

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        if (!await _rateLimiter.IsAllowedAsync($"login:{ip}", 5, TimeSpan.FromMinutes(5)))
        {
            ErrorMessage = "登录尝试过于频繁，请 5 分钟后再试";
            return Page();
        }

        var user = await _auth.ValidateCredentialsAsync(Username, password);

        if (user is null)
        {
            ErrorMessage = "用户名或密码错误";
            await _logRepo.CreateAsync(new LoginLog
            {
                Username = Username,
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                UserAgent = Request.Headers.UserAgent.ToString(),
                Status = LoginStatus.Failed,
                FailureReason = "用户名或密码错误"
            });
            return Page();
        }

        if (user.MfaEnabled)
        {
            TempData["MfaUserId"] = user.Id.ToString();
            TempData["MfaReturnUrl"] = ReturnUrl;
            return RedirectToPage("/MfaVerify");
        }

        await CompleteLoginAsync(user);
        return LocalRedirect(ReturnUrl);
    }

    private async Task CompleteLoginAsync(User user)
    {
        await _logRepo.CreateAsync(new LoginLog
        {
            UserId = user.Id,
            Username = user.Username,
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            UserAgent = Request.Headers.UserAgent.ToString(),
            Status = LoginStatus.Success
        });

        var sessionId = Guid.NewGuid().ToString("N");
        await _sessionStore.CreateAsync(new UserSession
        {
            SessionId = sessionId,
            UserId = user.Id,
            Username = user.Username,
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            UserAgent = Request.Headers.UserAgent.ToString(),
            CreatedAt = DateTime.UtcNow
        }, TimeSpan.FromHours(8));

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name,           user.Username),
            new Claim(ClaimTypes.Email,          user.Email),
            new Claim("session_id",              sessionId)
        };
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));
    }
}
