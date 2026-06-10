using System.Security.Claims;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Enums;
using IdentityFold.Core.Interfaces.Repositories;
using IdentityFold.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IdentityFold.Web.Pages;

public class LoginModel : PageModel
{
    private readonly IAuthService _auth;
    private readonly ILoginLogRepository _logRepo;

    public LoginModel(IAuthService auth, ILoginLogRepository logRepo)
    {
        _auth = auth;
        _logRepo = logRepo;
    }

    [BindProperty] public string Username { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
    public string ReturnUrl { get; set; } = "/";

    public void OnGet(string? returnUrl = null) => ReturnUrl = returnUrl ?? "/";

    public async Task<IActionResult> OnPostAsync(string password, string? returnUrl = null)
    {
        ReturnUrl = returnUrl ?? "/";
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

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name,           user.Username),
            new Claim(ClaimTypes.Email,          user.Email)
        };
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));
    }
}
