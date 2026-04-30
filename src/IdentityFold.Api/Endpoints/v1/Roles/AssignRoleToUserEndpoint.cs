using FastEndpoints;
using IdentityFold.Application.Features.Roles;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.Roles;

public class AssignRoleToUserEndpoint : Endpoint<AssignRoleToUserRequest, AssignRoleToUserResponse>
{
    private readonly IMediator _mediator;

    public AssignRoleToUserEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("/api/v1/roles/assign-to-user");
        AllowAnonymous();
    }

    public override async Task HandleAsync(AssignRoleToUserRequest req, CancellationToken ct)
    {
        var command = new AssignRoleToUser.Command(req.UserId, req.RoleId, req.ExpiresAt);
        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess)
        {
            AddError(result.Error!);
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        await Send.OkAsync(new AssignRoleToUserResponse
        {
            Success = true,
            Message = "角色分配成功"
        }, ct);
    }
}

public class AssignRoleToUserRequest
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public DateTime? ExpiresAt { get; set; }
}

public class AssignRoleToUserResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}
