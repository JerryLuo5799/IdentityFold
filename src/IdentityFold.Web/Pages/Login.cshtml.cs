using System.Security.Claims;
using IdentityFold.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IdentityFold.Web.Pages;

public class LoginModel : PageModel
{
    private readonly IAuthService _auth;
    public LoginModel(IAuthService auth) => _auth = auth;

    [BindProperty] public string Username { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
    public string ReturnUrl { get; set; } = "/";

    public void OnGet(string? returnUrl = null) => ReturnUrl = returnUrl ?? "/";

    public async Task<IActionResult> OnPostAsync(string password, string? returnUrl = null)
    {
        ReturnUrl = returnUrl ?? "/";
        var user = await _auth.ValidateCredentialsAsync(Username, password);
        if (user is null) { ErrorMessage = "用户名或密码错误"; return Page(); }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name,           user.Username),
            new Claim(ClaimTypes.Email,          user.Email)
        };
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));

        return LocalRedirect(ReturnUrl);
    }
}
