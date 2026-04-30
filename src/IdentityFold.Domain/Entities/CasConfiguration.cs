namespace IdentityFold.Domain.Entities;

public class CasConfiguration
{
    public Guid Id { get; private set; }
    public Guid ApplicationId { get; private set; }
    public string ServerUrl { get; private set; } = string.Empty;
    public string ServiceUrl { get; private set; } = string.Empty;
    public string Version { get; private set; } = "3.0";
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private CasConfiguration() { }

    public static CasConfiguration Create(
        Guid applicationId,
        string serverUrl,
        string serviceUrl,
        string version = "3.0")
    {
        return new CasConfiguration
        {
            Id = Guid.NewGuid(),
            ApplicationId = applicationId,
            ServerUrl = serverUrl,
            ServiceUrl = serviceUrl,
            Version = version,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(string serverUrl, string serviceUrl, string version)
    {
        ServerUrl = serverUrl;
        ServiceUrl = serviceUrl;
        Version = version;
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
