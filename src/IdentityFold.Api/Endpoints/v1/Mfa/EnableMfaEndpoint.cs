using FastEndpoints;
using IdentityFold.Application.Features.Mfa;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.Mfa;

public class EnableMfaEndpoint : EndpointWithoutRequest<EnableMfaResponse>
{
    private readonly IMediator _mediator;

    public EnableMfaEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("/api/v1/mfa/enable");
        AllowAnonymous(); // TODO: Require authentication
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        // TODO: Get user ID from authentication context
        var userId = Guid.Parse("de346209-a1a6-4ba8-9494-e71ececbddf4"); // Temporary hardcoded

        var command = new EnableMfa.Command(userId);
        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess)
        {
            AddError(result.Error!);
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        await Send.OkAsync(new EnableMfaResponse
        {
            Secret = result.Value!.Secret,
            QrCodeUri = result.Value.QrCodeUri
        }, ct);
    }
}

public class EnableMfaResponse
{
    public string Secret { get; set; } = string.Empty;
    public string QrCodeUri { get; set; } = string.Empty;
}
