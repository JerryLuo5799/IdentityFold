using FastEndpoints;
using IdentityFold.Application.Features.Auth;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.Auth;

public class ForgotPasswordEndpoint : Endpoint<ForgotPasswordRequest, ForgotPasswordResponse>
{
    private readonly IMediator _mediator;

    public ForgotPasswordEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("/api/v1/auth/forgot-password");
        AllowAnonymous();
    }

    public override async Task HandleAsync(ForgotPasswordRequest req, CancellationToken ct)
    {
        var command = new ForgotPassword.Command(req.Email);
        var result = await _mediator.Send(command, ct);

        await Send.OkAsync(new ForgotPasswordResponse
        {
            Success = true,
            Message = "如果该邮箱已注册，您将收到密码重置邮件"
        }, ct);
    }
}

public class ForgotPasswordRequest
{
    public string Email { get; set; } = string.Empty;
}

public class ForgotPasswordResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}
