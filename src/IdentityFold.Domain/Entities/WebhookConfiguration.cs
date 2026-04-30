namespace IdentityFold.Domain.Entities;

public class WebhookConfiguration
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Url { get; private set; } = string.Empty;
    public string Secret { get; private set; } = string.Empty;
    public string Events { get; private set; } = string.Empty; // JSON array of event types
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private WebhookConfiguration() { }

    public static WebhookConfiguration Create(
        string name,
        string url,
        string secret,
        string events)
    {
        return new WebhookConfiguration
        {
            Id = Guid.NewGuid(),
            Name = name,
            Url = url,
            Secret = secret,
            Events = events,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(string name, string url, string secret, string events)
    {
        Name = name;
        Url = url;
        Secret = secret;
        Events = events;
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
