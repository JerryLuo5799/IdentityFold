using FastEndpoints;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Api.Endpoints.v1.Tags;

public class CreateTagEndpoint : Endpoint<CreateTagRequest, CreateTagResponse>
{
    private readonly ITagRepository _repository;
    public CreateTagEndpoint(ITagRepository repository) => _repository = repository;

    public override void Configure()
    {
        Post("/api/v1/tags");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateTagRequest req, CancellationToken ct)
    {
        var tag = Tag.Create(req.Name, req.Color);
        await _repository.CreateAsync(tag, ct);

        await Send.OkAsync(new CreateTagResponse
        {
            Id = tag.Id,
            Name = tag.Name
        }, ct);
    }
}

public class CreateTagRequest
{
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = "#000000";
}

public class CreateTagResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
