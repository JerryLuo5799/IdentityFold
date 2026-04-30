using FastEndpoints;
using IdentityFold.Application.Features.Roles;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.Roles;

public class GetRoleEndpoint : EndpointWithoutRequest<GetRoleResponse>
{
    private readonly IMediator _mediator;

    public GetRoleEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Get("/api/v1/roles/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var id = Route<Guid>("id");
        var query = new GetRole.Query(id);

        var result = await _mediator.Send(query, ct);

        if (!result.IsSuccess)
        {
            AddError(result.Error!);
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        await Send.OkAsync(new GetRoleResponse
        {
            Id = result.Value!.Id,
            Name = result.Value.Name,
            Code = result.Value.Code,
            Description = result.Value.Description,
            IsGlobal = result.Value.IsGlobal,
            ApplicationId = result.Value.ApplicationId,
            CreatedAt = result.Value.CreatedAt
        }, ct);
    }
}

public class GetRoleResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsGlobal { get; set; }
    public Guid? ApplicationId { get; set; }
    public DateTime CreatedAt { get; set; }
}
