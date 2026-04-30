using FastEndpoints;
using IdentityFold.Application.Features.Users;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.Users;

public class SetPasswordEndpoint : Endpoint<SetPasswordRequest, SetPasswordResponse>
{
    private readonly IMediator _mediator;

    public SetPasswordEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("/api/v1/users/{id}/set-password");
        AllowAnonymous();
    }

    public override async Task HandleAsync(SetPasswordRequest req, CancellationToken ct)
    {
        var id = Route<Guid>("id");
        var command = new SetPassword.Command(id, req.Password);

        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess)
        {
            AddError(result.Error!);
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        await Send.OkAsync(new SetPasswordResponse
        {
            Success = true,
            Message = "密码设置成功"
        }, ct);
    }
}

public class SetPasswordRequest
{
    public string Password { get; set; } = string.Empty;
}

public class SetPasswordResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}
