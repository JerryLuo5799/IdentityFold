namespace IdentityFold.Application.Common.Interfaces;

public interface ITotpService
{
    string GenerateSecret();
    string GenerateCode(string secret);
    bool VerifyCode(string secret, string code);
    string GenerateQrCodeUri(string secret, string email, string issuer);
}
