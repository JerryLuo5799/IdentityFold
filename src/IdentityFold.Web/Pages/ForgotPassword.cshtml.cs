using IdentityFold.Core.Interfaces.Repositories;
using IdentityFold.Core.Interfaces.Services;
using IdentityFold.Web.Verification;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IdentityFold.Web.Pages;

public class ForgotPasswordModel : PageModel
{
    private readonly IUserRepository _userRepo;
    private readonly IEmailService _emailService;
    private readonly IVerificationCodeStore _codeStore;

    public ForgotPasswordModel(IUserRepository userRepo, IEmailService emailService, IVerificationCodeStore codeStore)
    {
        _userRepo = userRepo;
        _emailService = emailService;
        _codeStore = codeStore;
    }

    [BindProperty] public string Email { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
    public string? SuccessMessage { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _userRepo.FindByEmailAsync(Email);
        if (user is null)
        {
            // Don't reveal whether email exists
            SuccessMessage = "如果该邮箱已注册，验证码已发送";
            return Page();
        }

        var code = new Random().Next(100000, 999999).ToString();
        await _codeStore.StoreAsync(Email, code, TimeSpan.FromMinutes(10));

        await _emailService.SendAsync(
            Email,
            "IdentityFold 密码重置验证码",
            $"<p>您的验证码是：<strong>{code}</strong></p><p>有效期 10 分钟，请勿泄露给他人。</p>");

        SuccessMessage = "如果该邮箱已注册，验证码已发送";
        return Page();
    }
}
