using FastEndpoints;
using IdentityFold.Application.Features.Users;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.Users;

public class CreateUserEndpoint : Endpoint<CreateUserRequest, CreateUserResponse>
{
    private readonly IMediator _mediator;

    public CreateUserEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("/api/v1/users");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateUserRequest req, CancellationToken ct)
    {
        var command = new CreateUser.Command(
            req.Username,
            req.Email,
            req.Phone
        );

        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess)
        {
            AddError(result.Error!);
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        await Send.OkAsync(new CreateUserResponse
        {
            Id = result.Value!
        }, ct);
    }
}

public class CreateUserRequest
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
}

public class CreateUserResponse
{
    public Guid Id { get; set; }
}
