using FastEndpoints;
using IdentityFold.Application.Features.OidcClients;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.OidcClients;

public class CreateOidcClientEndpoint : Endpoint<CreateOidcClientRequest, CreateOidcClientResponse>
{
    private readonly IMediator _mediator;

    public CreateOidcClientEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("/api/v1/clients");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateOidcClientRequest req, CancellationToken ct)
    {
        var command = new CreateOidcClient.Command(
            req.Name,
            req.ClientId,
            req.Description
        );

        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess)
        {
            AddError(result.Error!);
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        await Send.OkAsync(new CreateOidcClientResponse
        {
            Id = result.Value
        }, ct);
    }
}

public class CreateOidcClientRequest
{
    public string Name { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class CreateOidcClientResponse
{
    public Guid Id { get; set; }
}
