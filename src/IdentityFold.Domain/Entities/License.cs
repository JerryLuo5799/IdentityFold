namespace IdentityFold.Domain.Entities;

public class License
{
    public Guid Id { get; private set; }
    public string LicenseKey { get; private set; } = string.Empty;
    public string Edition { get; private set; } = string.Empty; // Community, Professional, Enterprise, Private
    public DateTime IssuedAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public string Features { get; private set; } = string.Empty; // JSON array of enabled features
    public int MaxUsers { get; private set; }
    public int MaxApplications { get; private set; }
    public string OrganizationName { get; private set; } = string.Empty;
    public string ContactEmail { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private License() { }

    public static License Create(
        string licenseKey,
        string edition,
        DateTime expiresAt,
        string features,
        int maxUsers,
        int maxApplications,
        string organizationName,
        string contactEmail)
    {
        return new License
        {
            Id = Guid.NewGuid(),
            LicenseKey = licenseKey,
            Edition = edition,
            IssuedAt = DateTime.UtcNow,
            ExpiresAt = expiresAt,
            Features = features,
            MaxUsers = maxUsers,
            MaxApplications = maxApplications,
            OrganizationName = organizationName,
            ContactEmail = contactEmail,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public bool IsExpired => DateTime.UtcNow > ExpiresAt;

    public void Deactivate()
    {
        IsActive = false;
    }
}
