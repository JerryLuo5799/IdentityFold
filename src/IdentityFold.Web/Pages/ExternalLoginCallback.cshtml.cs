using System.Security.Claims;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Enums;
using IdentityFold.Core.Interfaces.Repositories;
using IdentityFold.Core.Interfaces.Services;
using IdentityFold.Web.Session;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IdentityFold.Web.Pages;

public class ExternalLoginCallbackModel : PageModel
{
    private readonly IUserRepository _userRepo;
    private readonly IUserExternalLoginRepository _extLoginRepo;
    private readonly IAuthService _authService;
    private readonly ILoginLogRepository _logRepo;
    private readonly ISessionStore _sessionStore;

    public ExternalLoginCallbackModel(
        IUserRepository userRepo,
        IUserExternalLoginRepository extLoginRepo,
        IAuthService authService,
        ILoginLogRepository logRepo,
        ISessionStore sessionStore)
    {
        _userRepo = userRepo;
        _extLoginRepo = extLoginRepo;
        _authService = authService;
        _logRepo = logRepo;
        _sessionStore = sessionStore;
    }

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(string? returnUrl = null)
    {
        var result = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        if (!result.Succeeded || result.Principal is null)
        {
            ErrorMessage = "外部登录失败，请重试";
            return RedirectToPage("/Login");
        }

        var provider = result.Properties.Items[".AuthScheme"] ?? "unknown";
        var providerUserId = result.Principal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
        var email = result.Principal.FindFirst(ClaimTypes.Email)?.Value ?? "";
        var name = result.Principal.FindFirst(ClaimTypes.Name)?.Value ?? email;

        // Check for existing link
        var extLogin = await _extLoginRepo.FindAsync(provider, providerUserId);
        User user;

        if (extLogin is not null)
        {
            user = await _userRepo.FindByIdAsync(extLogin.UserId);
            if (user is null)
            {
                ErrorMessage = "关联的本地用户不存在";
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return RedirectToPage("/Login");
            }
        }
        else
        {
            // Auto-create user if not exists
            user = await _userRepo.FindByEmailAsync(email);
            if (user is null)
            {
                user = await _userRepo.CreateAsync(new User
                {
                    Username = name.Replace(" ", "_").Replace("@", "_at_") + "_" + provider.ToLowerInvariant(),
                    Email = email,
                    PasswordHash = _authService.HashPassword(Guid.NewGuid().ToString("N")),
                    Status = UserStatus.Active
                });
            }

            await _extLoginRepo.CreateAsync(new UserExternalLogin
            {
                UserId = user.Id,
                Provider = provider,
                ProviderUserId = providerUserId
            });
        }

        // Record login log
        await _logRepo.CreateAsync(new LoginLog
        {
            UserId = user.Id,
            Username = user.Username,
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            UserAgent = Request.Headers.UserAgent.ToString(),
            Status = LoginStatus.Success
        });

        // Create session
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

        // Re-sign-in with our own claims
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name,           user.Username),
            new Claim(ClaimTypes.Email,          user.Email),
            new Claim("session_id",              sessionId)
        };
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)),
            new AuthenticationProperties { IsPersistent = true });

        return LocalRedirect(returnUrl ?? "/");
    }
}
