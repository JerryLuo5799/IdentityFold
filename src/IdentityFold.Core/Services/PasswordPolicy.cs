using IdentityFold.Core.Interfaces.Services;

namespace IdentityFold.Core.Services;

public class PasswordPolicy : IPasswordPolicy
{
    public (bool IsValid, string ErrorMessage) Validate(string password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8)
            return (false, "密码长度至少为 8 位");

        var hasUpper = password.Any(char.IsUpper);
        var hasLower = password.Any(char.IsLower);
        var hasDigit = password.Any(char.IsDigit);
        var hasSpecial = password.Any(c => !char.IsLetterOrDigit(c));

        var score = (hasUpper ? 1 : 0) + (hasLower ? 1 : 0) + (hasDigit ? 1 : 0) + (hasSpecial ? 1 : 0);
        if (score < 2)
            return (false, "密码需包含大写字母、小写字母、数字、特殊字符中的至少两种");

        return (true, "");
    }
}
