using FastEndpoints;
using IdentityFold.Application.Features.Departments;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.Departments;

public class CreateDepartmentEndpoint : Endpoint<CreateDepartmentRequest, CreateDepartmentResponse>
{
    private readonly IMediator _mediator;

    public CreateDepartmentEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("/api/v1/departments");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateDepartmentRequest req, CancellationToken ct)
    {
        var command = new CreateDepartment.Command(
            req.Name,
            req.Code,
            req.ParentId
        );

        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess)
        {
            AddError(result.Error!);
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        await Send.OkAsync(new CreateDepartmentResponse
        {
            Id = result.Value
        }, ct);
    }
}

public class CreateDepartmentRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public Guid? ParentId { get; set; }
}

public class CreateDepartmentResponse
{
    public Guid Id { get; set; }
}
