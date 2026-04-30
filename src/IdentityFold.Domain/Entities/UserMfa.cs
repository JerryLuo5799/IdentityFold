namespace IdentityFold.Domain.Entities;

public class UserMfa
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Secret { get; private set; } = string.Empty;
    public bool IsEnabled { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? EnabledAt { get; private set; }

    private UserMfa() { }

    public static UserMfa Create(Guid userId, string secret)
    {
        return new UserMfa
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Secret = secret,
            IsEnabled = false,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Enable()
    {
        IsEnabled = true;
        EnabledAt = DateTime.UtcNow;
    }

    public void Disable()
    {
        IsEnabled = false;
        EnabledAt = null;
    }
}
