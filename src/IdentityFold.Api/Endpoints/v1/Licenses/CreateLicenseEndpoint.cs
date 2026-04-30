using FastEndpoints;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Api.Endpoints.v1.Licenses;

public class CreateLicenseEndpoint : Endpoint<CreateLicenseRequest, CreateLicenseResponse>
{
    private readonly ILicenseRepository _repository;
    public CreateLicenseEndpoint(ILicenseRepository repository) => _repository = repository;

    public override void Configure()
    {
        Post("/api/v1/licenses");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateLicenseRequest req, CancellationToken ct)
    {
        var license = License.Create(
            req.LicenseKey, req.Edition, req.ExpiresAt, req.Features,
            req.MaxUsers, req.MaxApplications, req.OrganizationName, req.ContactEmail);

        await _repository.CreateAsync(license, ct);

        await Send.OkAsync(new CreateLicenseResponse
        {
            Id = license.Id,
            LicenseKey = license.LicenseKey,
            Edition = license.Edition
        }, ct);
    }
}

public class CreateLicenseRequest
{
    public string LicenseKey { get; set; } = string.Empty;
    public string Edition { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public string Features { get; set; } = string.Empty;
    public int MaxUsers { get; set; }
    public int MaxApplications { get; set; }
    public string OrganizationName { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
}

public class CreateLicenseResponse
{
    public Guid Id { get; set; }
    public string LicenseKey { get; set; } = string.Empty;
    public string Edition { get; set; } = string.Empty;
}
