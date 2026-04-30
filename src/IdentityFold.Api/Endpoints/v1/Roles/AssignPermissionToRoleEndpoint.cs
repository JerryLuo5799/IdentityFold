using FastEndpoints;
using IdentityFold.Application.Features.Roles;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.Roles;

public class AssignPermissionToRoleEndpoint : Endpoint<AssignPermissionToRoleRequest, AssignPermissionToRoleResponse>
{
    private readonly IMediator _mediator;

    public AssignPermissionToRoleEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("/api/v1/roles/assign-permission");
        AllowAnonymous();
    }

    public override async Task HandleAsync(AssignPermissionToRoleRequest req, CancellationToken ct)
    {
        var command = new AssignPermissionToRole.Command(req.RoleId, req.PermissionId);
        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess)
        {
            AddError(result.Error!);
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        await Send.OkAsync(new AssignPermissionToRoleResponse
        {
            Success = true,
            Message = "权限分配成功"
        }, ct);
    }
}

public class AssignPermissionToRoleRequest
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }
}

public class AssignPermissionToRoleResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}
