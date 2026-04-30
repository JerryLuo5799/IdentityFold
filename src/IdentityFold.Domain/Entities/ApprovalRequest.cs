namespace IdentityFold.Domain.Entities;

public class ApprovalRequest
{
    public Guid Id { get; private set; }
    public Guid WorkflowId { get; private set; }
    public Guid RequesterId { get; private set; }
    public string RequestType { get; private set; } = string.Empty; // Permission, Application, Role
    public string RequestData { get; private set; } = string.Empty; // JSON data
    public string Status { get; private set; } = string.Empty; // Pending, Approved, Rejected, Cancelled
    public string? CurrentApproverId { get; private set; }
    public int CurrentStep { get; private set; }
    public string? Comments { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    private ApprovalRequest() { }

    public static ApprovalRequest Create(
        Guid workflowId,
        Guid requesterId,
        string requestType,
        string requestData)
    {
        return new ApprovalRequest
        {
            Id = Guid.NewGuid(),
            WorkflowId = workflowId,
            RequesterId = requesterId,
            RequestType = requestType,
            RequestData = requestData,
            Status = "Pending",
            CurrentStep = 0,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Approve(string? comments)
    {
        Status = "Approved";
        Comments = comments;
        CompletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reject(string? comments)
    {
        Status = "Rejected";
        Comments = comments;
        CompletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        Status = "Cancelled";
        CompletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MoveToNextStep(string nextApproverId)
    {
        CurrentStep++;
        CurrentApproverId = nextApproverId;
        UpdatedAt = DateTime.UtcNow;
    }
}
