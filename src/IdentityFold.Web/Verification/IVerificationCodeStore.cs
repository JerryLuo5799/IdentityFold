namespace IdentityFold.Web.Verification;

public interface IVerificationCodeStore
{
    Task StoreAsync(string email, string code, TimeSpan expiry);
    Task<bool> VerifyAsync(string email, string code);
    Task RemoveAsync(string email);
}
