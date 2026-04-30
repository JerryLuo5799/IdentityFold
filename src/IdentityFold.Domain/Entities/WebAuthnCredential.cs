namespace IdentityFold.Domain.Entities;

public class WebAuthnCredential
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string CredentialId { get; private set; } = string.Empty;
    public string PublicKey { get; private set; } = string.Empty;
    public string Counter { get; private set; } = "0";
    public string DeviceName { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime? LastUsedAt { get; private set; }

    private WebAuthnCredential() { }

    public static WebAuthnCredential Create(
        Guid userId,
        string credentialId,
        string publicKey,
        string deviceName)
    {
        return new WebAuthnCredential
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CredentialId = credentialId,
            PublicKey = publicKey,
            Counter = "0",
            DeviceName = deviceName,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void UpdateCounter(string counter)
    {
        Counter = counter;
        LastUsedAt = DateTime.UtcNow;
    }
}
