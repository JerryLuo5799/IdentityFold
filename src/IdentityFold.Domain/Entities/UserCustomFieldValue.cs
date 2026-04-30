namespace IdentityFold.Domain.Entities;

public class UserCustomFieldValue
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid CustomFieldId { get; private set; }
    public string Value { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private UserCustomFieldValue() { }

    public static UserCustomFieldValue Create(Guid userId, Guid customFieldId, string value)
    {
        return new UserCustomFieldValue
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CustomFieldId = customFieldId,
            Value = value,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(string value)
    {
        Value = value;
        UpdatedAt = DateTime.UtcNow;
    }
}
