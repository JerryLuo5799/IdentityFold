namespace IdentityFold.Core.Interfaces.Services;

public interface IPasswordPolicy
{
    (bool IsValid, string ErrorMessage) Validate(string password);
}
