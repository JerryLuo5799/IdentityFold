namespace IdentityFold.Domain.Entities;

public class UserTag
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid TagId { get; private set; }
    public DateTime AssignedAt { get; private set; }

    private UserTag() { }

    public static UserTag Create(Guid userId, Guid tagId)
    {
        return new UserTag
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TagId = tagId,
            AssignedAt = DateTime.UtcNow
        };
    }
}
