using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IdentityFold.Web.Pages;

public class ExternalLoginModel : PageModel
{
    public IActionResult OnGet(string provider, string? returnUrl = null)
    {
        var redirectUrl = Url.Page("/ExternalLoginCallback", pageHandler: null, values: new { returnUrl });
        var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
        return new ChallengeResult(provider, properties);
    }
}
