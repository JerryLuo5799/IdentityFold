using FastEndpoints;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Api.Endpoints.v1.Webhooks;

public class CreateWebhookConfigurationEndpoint : Endpoint<CreateWebhookConfigurationRequest, CreateWebhookConfigurationResponse>
{
    private readonly IWebhookConfigurationRepository _repository;
    public CreateWebhookConfigurationEndpoint(IWebhookConfigurationRepository repository) => _repository = repository;

    public override void Configure()
    {
        Post("/api/v1/webhooks");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateWebhookConfigurationRequest req, CancellationToken ct)
    {
        var config = WebhookConfiguration.Create(req.Name, req.Url, req.Secret, req.Events);
        await _repository.CreateAsync(config, ct);

        await Send.OkAsync(new CreateWebhookConfigurationResponse
        {
            Id = config.Id,
            Name = config.Name,
            Url = config.Url
        }, ct);
    }
}

public class CreateWebhookConfigurationRequest
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Secret { get; set; } = string.Empty;
    public string Events { get; set; } = string.Empty;
}

public class CreateWebhookConfigurationResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}
