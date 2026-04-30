namespace IdentityFold.Domain.Entities;

public class Tag
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Color { get; private set; } = "#000000";
    public DateTime CreatedAt { get; private set; }

    private Tag() { }

    public static Tag Create(string name, string color = "#000000")
    {
        return new Tag
        {
            Id = Guid.NewGuid(),
            Name = name,
            Color = color,
            CreatedAt = DateTime.UtcNow
        };
    }
}
