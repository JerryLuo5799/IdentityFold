using FastEndpoints;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Api.Endpoints.v1.Approvals;

public class ProcessApprovalEndpoint : Endpoint<ProcessApprovalRequest, ProcessApprovalResponse>
{
    private readonly IApprovalRequestRepository _requestRepository;
    private readonly IApprovalHistoryRepository _historyRepository;

    public ProcessApprovalEndpoint(
        IApprovalRequestRepository requestRepository,
        IApprovalHistoryRepository historyRepository)
    {
        _requestRepository = requestRepository;
        _historyRepository = historyRepository;
    }

    public override void Configure()
    {
        Post("/api/v1/approval-requests/{id}/process");
        AllowAnonymous();
    }

    public override async Task HandleAsync(ProcessApprovalRequest req, CancellationToken ct)
    {
        var id = Route<Guid>("id");
        var request = await _requestRepository.GetByIdAsync(id, ct);

        if (request == null)
        {
            AddError("审批请求不存在");
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        if (request.Status != "Pending")
        {
            AddError("审批请求已处理");
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        // Record history
        var history = ApprovalHistory.Create(request.Id, req.ApproverId, req.Action, req.Comments);
        await _historyRepository.CreateAsync(history, ct);

        // Update request status
        if (req.Action == "Approved")
        {
            request.Approve(req.Comments);
        }
        else if (req.Action == "Rejected")
        {
            request.Reject(req.Comments);
        }

        await _requestRepository.UpdateAsync(request, ct);

        await Send.OkAsync(new ProcessApprovalResponse
        {
            Success = true,
            Status = request.Status
        }, ct);
    }
}

public class ProcessApprovalRequest
{
    public Guid ApproverId { get; set; }
    public string Action { get; set; } = string.Empty; // Approved, Rejected
    public string? Comments { get; set; }
}

public class ProcessApprovalResponse
{
    public bool Success { get; set; }
    public string Status { get; set; } = string.Empty;
}
