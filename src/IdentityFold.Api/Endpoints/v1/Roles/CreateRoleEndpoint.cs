using FastEndpoints;
using IdentityFold.Application.Features.Roles;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.Roles;

public class CreateRoleEndpoint : Endpoint<CreateRoleRequest, CreateRoleResponse>
{
    private readonly IMediator _mediator;

    public CreateRoleEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("/api/v1/roles");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateRoleRequest req, CancellationToken ct)
    {
        var command = new CreateRole.Command(
            req.Name,
            req.Code,
            req.Description,
            req.IsGlobal,
            req.ApplicationId
        );

        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess)
        {
            AddError(result.Error!);
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        await Send.OkAsync(new CreateRoleResponse
        {
            Id = result.Value
        }, ct);
    }
}

public class CreateRoleRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsGlobal { get; set; } = true;
    public Guid? ApplicationId { get; set; }
}

public class CreateRoleResponse
{
    public Guid Id { get; set; }
}
