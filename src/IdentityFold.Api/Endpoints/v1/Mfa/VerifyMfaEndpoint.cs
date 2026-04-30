using FastEndpoints;
using IdentityFold.Application.Features.Mfa;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.Mfa;

public class VerifyMfaEndpoint : Endpoint<VerifyMfaRequest, VerifyMfaResponse>
{
    private readonly IMediator _mediator;

    public VerifyMfaEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("/api/v1/mfa/verify");
        AllowAnonymous(); // TODO: Require authentication
    }

    public override async Task HandleAsync(VerifyMfaRequest req, CancellationToken ct)
    {
        // TODO: Get user ID from authentication context
        var userId = Guid.Parse("de346209-a1a6-4ba8-9494-e71ececbddf4"); // Temporary hardcoded

        var command = new VerifyMfa.Command(userId, req.Code);
        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess)
        {
            AddError(result.Error!);
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        await Send.OkAsync(new VerifyMfaResponse
        {
            IsValid = result.Value
        }, ct);
    }
}

public class VerifyMfaRequest
{
    public string Code { get; set; } = string.Empty;
}

public class VerifyMfaResponse
{
    public bool IsValid { get; set; }
}
