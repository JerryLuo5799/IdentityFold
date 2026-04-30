using FastEndpoints;
using IdentityFold.Application.Features.OidcClients;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.OidcClients;

public class GetOidcClientEndpoint : EndpointWithoutRequest<GetOidcClientResponse>
{
    private readonly IMediator _mediator;

    public GetOidcClientEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Get("/api/v1/clients/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var id = Route<Guid>("id");
        var query = new GetOidcClient.Query(id);

        var result = await _mediator.Send(query, ct);

        if (!result.IsSuccess)
        {
            AddError(result.Error!);
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        await Send.OkAsync(new GetOidcClientResponse
        {
            Id = result.Value!.Id,
            Name = result.Value.Name,
            ClientId = result.Value.ClientId,
            ClientSecret = result.Value.ClientSecret,
            Description = result.Value.Description,
            Icon = result.Value.Icon,
            Status = result.Value.Status,
            RedirectUris = result.Value.RedirectUris,
            AccessTokenLifetime = result.Value.AccessTokenLifetime,
            RefreshTokenLifetime = result.Value.RefreshTokenLifetime,
            CreatedAt = result.Value.CreatedAt
        }, ct);
    }
}

public class GetOidcClientResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Icon { get; set; }
    public string Status { get; set; } = string.Empty;
    public string[] RedirectUris { get; set; } = Array.Empty<string>();
    public int AccessTokenLifetime { get; set; }
    public int RefreshTokenLifetime { get; set; }
    public DateTime CreatedAt { get; set; }
}
