using FastEndpoints;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Api.Endpoints.v1.Approvals;

public class CreateApprovalRequestEndpoint : Endpoint<CreateApprovalRequestRequest, CreateApprovalRequestResponse>
{
    private readonly IApprovalRequestRepository _repository;
    public CreateApprovalRequestEndpoint(IApprovalRequestRepository repository) => _repository = repository;

    public override void Configure()
    {
        Post("/api/v1/approval-requests");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateApprovalRequestRequest req, CancellationToken ct)
    {
        var request = ApprovalRequest.Create(
            req.WorkflowId, req.RequesterId, req.RequestType, req.RequestData);

        await _repository.CreateAsync(request, ct);

        await Send.OkAsync(new CreateApprovalRequestResponse
        {
            Id = request.Id,
            Status = request.Status
        }, ct);
    }
}

public class CreateApprovalRequestRequest
{
    public Guid WorkflowId { get; set; }
    public Guid RequesterId { get; set; }
    public string RequestType { get; set; } = string.Empty;
    public string RequestData { get; set; } = string.Empty;
}

public class CreateApprovalRequestResponse
{
    public Guid Id { get; set; }
    public string Status { get; set; } = string.Empty;
}
