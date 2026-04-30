using FastEndpoints;
using IdentityFold.Application.Features.Departments;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.Departments;

public class GetDepartmentEndpoint : EndpointWithoutRequest<GetDepartmentResponse>
{
    private readonly IMediator _mediator;

    public GetDepartmentEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Get("/api/v1/departments/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var id = Route<Guid>("id");
        var query = new GetDepartment.Query(id);

        var result = await _mediator.Send(query, ct);

        if (!result.IsSuccess)
        {
            AddError(result.Error!);
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        await Send.OkAsync(new GetDepartmentResponse
        {
            Id = result.Value!.Id,
            Name = result.Value.Name,
            Code = result.Value.Code,
            ParentId = result.Value.ParentId,
            ManagerId = result.Value.ManagerId,
            CreatedAt = result.Value.CreatedAt
        }, ct);
    }
}

public class GetDepartmentResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public Guid? ParentId { get; set; }
    public string? ManagerId { get; set; }
    public DateTime CreatedAt { get; set; }
}
