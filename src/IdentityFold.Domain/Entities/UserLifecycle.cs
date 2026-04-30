namespace IdentityFold.Domain.Entities;

public class UserLifecycle
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Status { get; private set; } = string.Empty; // Active, OnLeave, Transferred, Offboarded
    public DateTime? OnboardedAt { get; private set; }
    public DateTime? LastLoginAt { get; private set; }
    public DateTime? OffboardedAt { get; private set; }
    public string? OffboardReason { get; private set; }
    public Guid? DelegateUserId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private UserLifecycle() { }

    public static UserLifecycle Create(Guid userId)
    {
        return new UserLifecycle
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Status = "Active",
            OnboardedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetOnLeave(Guid? delegateUserId)
    {
        Status = "OnLeave";
        DelegateUserId = delegateUserId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetActive()
    {
        Status = "Active";
        DelegateUserId = null;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetTransferred()
    {
        Status = "Transferred";
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetOffboarded(string reason)
    {
        Status = "Offboarded";
        OffboardedAt = DateTime.UtcNow;
        OffboardReason = reason;
        UpdatedAt = DateTime.UtcNow;
    }
}
