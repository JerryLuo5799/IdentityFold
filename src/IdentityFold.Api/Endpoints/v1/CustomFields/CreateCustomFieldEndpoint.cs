using FastEndpoints;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Api.Endpoints.v1.CustomFields;

public class CreateCustomFieldEndpoint : Endpoint<CreateCustomFieldRequest, CreateCustomFieldResponse>
{
    private readonly ICustomFieldRepository _repository;
    public CreateCustomFieldEndpoint(ICustomFieldRepository repository) => _repository = repository;

    public override void Configure()
    {
        Post("/api/v1/custom-fields");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateCustomFieldRequest req, CancellationToken ct)
    {
        var field = CustomField.Create(
            req.Name, req.Code, req.FieldType, req.Options,
            req.Group, req.IsRequired, req.SortOrder);

        await _repository.CreateAsync(field, ct);

        await Send.OkAsync(new CreateCustomFieldResponse
        {
            Id = field.Id,
            Name = field.Name,
            Code = field.Code
        }, ct);
    }
}

public class CreateCustomFieldRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string FieldType { get; set; } = string.Empty;
    public string? Options { get; set; }
    public string Group { get; set; } = string.Empty;
    public bool IsRequired { get; set; }
    public int SortOrder { get; set; }
}

public class CreateCustomFieldResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}
