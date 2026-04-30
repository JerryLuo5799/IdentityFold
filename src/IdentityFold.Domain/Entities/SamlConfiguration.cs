namespace IdentityFold.Domain.Entities;

public class SamlConfiguration
{
    public Guid Id { get; private set; }
    public Guid ApplicationId { get; private set; }
    public string EntityId { get; private set; } = string.Empty;
    public string MetadataUrl { get; private set; } = string.Empty;
    public string Certificate { get; private set; } = string.Empty;
    public string SignOnUrl { get; private set; } = string.Empty;
    public string LogoutUrl { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private SamlConfiguration() { }

    public static SamlConfiguration Create(
        Guid applicationId,
        string entityId,
        string metadataUrl,
        string certificate,
        string signOnUrl,
        string logoutUrl)
    {
        return new SamlConfiguration
        {
            Id = Guid.NewGuid(),
            ApplicationId = applicationId,
            EntityId = entityId,
            MetadataUrl = metadataUrl,
            Certificate = certificate,
            SignOnUrl = signOnUrl,
            LogoutUrl = logoutUrl,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(string entityId, string metadataUrl, string certificate, string signOnUrl, string logoutUrl)
    {
        EntityId = entityId;
        MetadataUrl = metadataUrl;
        Certificate = certificate;
        SignOnUrl = signOnUrl;
        LogoutUrl = logoutUrl;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
