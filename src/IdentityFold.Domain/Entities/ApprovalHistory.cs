namespace IdentityFold.Domain.Entities;

public class ApprovalHistory
{
    public Guid Id { get; private set; }
    public Guid ApprovalRequestId { get; private set; }
    public Guid ApproverId { get; private set; }
    public string Action { get; private set; } = string.Empty; // Approved, Rejected, Commented
    public string? Comments { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private ApprovalHistory() { }

    public static ApprovalHistory Create(
        Guid approvalRequestId,
        Guid approverId,
        string action,
        string? comments)
    {
        return new ApprovalHistory
        {
            Id = Guid.NewGuid(),
            ApprovalRequestId = approvalRequestId,
            ApproverId = approverId,
            Action = action,
            Comments = comments,
            CreatedAt = DateTime.UtcNow
        };
    }
}
