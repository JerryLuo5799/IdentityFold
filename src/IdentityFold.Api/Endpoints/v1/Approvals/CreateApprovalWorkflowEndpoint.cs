using FastEndpoints;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Api.Endpoints.v1.Approvals;

public class CreateApprovalWorkflowEndpoint : Endpoint<CreateApprovalWorkflowRequest, CreateApprovalWorkflowResponse>
{
    private readonly IApprovalWorkflowRepository _repository;
    public CreateApprovalWorkflowEndpoint(IApprovalWorkflowRepository repository) => _repository = repository;

    public override void Configure()
    {
        Post("/api/v1/approval-workflows");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateApprovalWorkflowRequest req, CancellationToken ct)
    {
        var workflow = ApprovalWorkflow.Create(req.Name, req.Description, req.Steps);
        await _repository.CreateAsync(workflow, ct);

        await Send.OkAsync(new CreateApprovalWorkflowResponse
        {
            Id = workflow.Id,
            Name = workflow.Name
        }, ct);
    }
}

public class CreateApprovalWorkflowRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Steps { get; set; } = string.Empty;
}

public class CreateApprovalWorkflowResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
