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

public class MfaVerifyModel : PageModel
{
    private readonly IUserRepository _userRepo;
    private readonly IMfaService _mfaService;
    private readonly ILoginLogRepository _logRepo;
    private readonly ISessionStore _sessionStore;
    private readonly IRateLimiter _rateLimiter;

    public MfaVerifyModel(IUserRepository userRepo, IMfaService mfaService, ILoginLogRepository logRepo, ISessionStore sessionStore, IRateLimiter rateLimiter)
    {
        _userRepo = userRepo;
        _mfaService = mfaService;
        _logRepo = logRepo;
        _sessionStore = sessionStore;
        _rateLimiter = rateLimiter;
    }

    [BindProperty] public string Code { get; set; } = string.Empty;
    [BindProperty] public string ReturnUrl { get; set; } = "/";
    public string? ErrorMessage { get; set; }

    public IActionResult OnGet()
    {
        if (TempData["MfaUserId"] is not string userIdStr || !long.TryParse(userIdStr, out _))
        {
            return RedirectToPage("/Login");
        }
        ReturnUrl = TempData["MfaReturnUrl"] as string ?? "/";
        TempData.Keep("MfaUserId");
        TempData.Keep("MfaReturnUrl");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (TempData["MfaUserId"] is not string userIdStr || !long.TryParse(userIdStr, out var userId))
        {
            return RedirectToPage("/Login");
        }

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        if (!await _rateLimiter.IsAllowedAsync($"mfa:{ip}", 5, TimeSpan.FromMinutes(5)))
        {
            ErrorMessage = "验证尝试过于频繁，请 5 分钟后再试";
            TempData.Keep("MfaUserId");
            TempData.Keep("MfaReturnUrl");
            return Page();
        }

        var user = await _userRepo.FindByIdAsync(userId);
        if (user is null || !user.MfaEnabled || string.IsNullOrEmpty(user.MfaSecret))
        {
            return RedirectToPage("/Login");
        }

        if (!_mfaService.ValidateCode(user.MfaSecret, Code, DateTime.UtcNow))
        {
            ErrorMessage = "验证码错误或已过期";
            await _logRepo.CreateAsync(new LoginLog
            {
                UserId = user.Id,
                Username = user.Username,
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                UserAgent = Request.Headers.UserAgent.ToString(),
                Status = LoginStatus.Failed,
                FailureReason = "MFA 验证码错误"
            });
            TempData.Keep("MfaUserId");
            TempData.Keep("MfaReturnUrl");
            return Page();
        }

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

        return LocalRedirect(ReturnUrl);
    }
}
