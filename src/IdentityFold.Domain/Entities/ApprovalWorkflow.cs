namespace IdentityFold.Domain.Entities;

public class ApprovalWorkflow
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Steps { get; private set; } = string.Empty; // JSON array of approval steps
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private ApprovalWorkflow() { }

    public static ApprovalWorkflow Create(string name, string description, string steps)
    {
        return new ApprovalWorkflow
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = description,
            Steps = steps,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(string name, string description, string steps)
    {
        Name = name;
        Description = description;
        Steps = steps;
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
