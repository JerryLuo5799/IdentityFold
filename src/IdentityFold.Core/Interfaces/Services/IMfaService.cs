namespace IdentityFold.Core.Interfaces.Services;

public interface IMfaService
{
    string GenerateSecret();
    string GetQrCodeUri(string username, string secret);
    string GenerateCode(string secret, DateTime timestamp);
    bool ValidateCode(string secret, string code, DateTime timestamp);
}
