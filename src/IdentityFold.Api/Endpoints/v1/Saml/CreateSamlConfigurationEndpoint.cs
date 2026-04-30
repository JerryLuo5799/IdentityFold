using FastEndpoints;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Api.Endpoints.v1.Saml;

public class CreateSamlConfigurationEndpoint : Endpoint<CreateSamlConfigurationRequest, CreateSamlConfigurationResponse>
{
    private readonly ISamlConfigurationRepository _repository;
    public CreateSamlConfigurationEndpoint(ISamlConfigurationRepository repository) => _repository = repository;

    public override void Configure()
    {
        Post("/api/v1/saml/configurations");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateSamlConfigurationRequest req, CancellationToken ct)
    {
        var config = SamlConfiguration.Create(
            req.ApplicationId, req.EntityId, req.MetadataUrl,
            req.Certificate, req.SignOnUrl, req.LogoutUrl);

        await _repository.CreateAsync(config, ct);

        await Send.OkAsync(new CreateSamlConfigurationResponse
        {
            Id = config.Id,
            EntityId = config.EntityId
        }, ct);
    }
}

public class CreateSamlConfigurationRequest
{
    public Guid ApplicationId { get; set; }
    public string EntityId { get; set; } = string.Empty;
    public string MetadataUrl { get; set; } = string.Empty;
    public string Certificate { get; set; } = string.Empty;
    public string SignOnUrl { get; set; } = string.Empty;
    public string LogoutUrl { get; set; } = string.Empty;
}

public class CreateSamlConfigurationResponse
{
    public Guid Id { get; set; }
    public string EntityId { get; set; } = string.Empty;
}
