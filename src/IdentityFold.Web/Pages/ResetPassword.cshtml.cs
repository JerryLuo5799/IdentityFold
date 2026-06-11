using IdentityFold.Core.Interfaces.Repositories;
using IdentityFold.Core.Interfaces.Services;
using IdentityFold.Web.Verification;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IdentityFold.Web.Pages;

public class ResetPasswordModel : PageModel
{
    private readonly IUserRepository _userRepo;
    private readonly IAuthService _authService;
    private readonly IVerificationCodeStore _codeStore;
    private readonly IPasswordPolicy _passwordPolicy;

    public ResetPasswordModel(IUserRepository userRepo, IAuthService authService, IVerificationCodeStore codeStore, IPasswordPolicy passwordPolicy)
    {
        _userRepo = userRepo;
        _authService = authService;
        _codeStore = codeStore;
        _passwordPolicy = passwordPolicy;
    }

    [BindProperty] public string Email { get; set; } = string.Empty;
    [BindProperty] public string Code { get; set; } = string.Empty;
    [BindProperty] public string NewPassword { get; set; } = string.Empty;
    [BindProperty] public string ConfirmPassword { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
    public string? SuccessMessage { get; set; }

    public void OnGet(string email)
    {
        Email = email;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (NewPassword != ConfirmPassword)
        {
            ErrorMessage = "两次输入的密码不一致";
            return Page();
        }

        var (valid, error) = _passwordPolicy.Validate(NewPassword);
        if (!valid)
        {
            ErrorMessage = error;
            return Page();
        }

        if (!await _codeStore.VerifyAsync(Email, Code))
        {
            ErrorMessage = "验证码错误或已过期";
            return Page();
        }

        var user = await _userRepo.FindByEmailAsync(Email);
        if (user is null)
        {
            ErrorMessage = "用户不存在";
            return Page();
        }

        user.PasswordHash = _authService.HashPassword(NewPassword);
        await _userRepo.UpdateAsync(user);
        await _codeStore.RemoveAsync(Email);

        SuccessMessage = "密码重置成功，请返回登录";
        return Page();
    }
}
