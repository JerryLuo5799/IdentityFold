using FastEndpoints;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Api.Endpoints.v1.PasswordPolicies;

public class CreatePasswordPolicyEndpoint : Endpoint<CreatePasswordPolicyRequest, CreatePasswordPolicyResponse>
{
    private readonly IPasswordPolicyRepository _repository;
    public CreatePasswordPolicyEndpoint(IPasswordPolicyRepository repository) => _repository = repository;

    public override void Configure()
    {
        Post("/api/v1/password-policies");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreatePasswordPolicyRequest req, CancellationToken ct)
    {
        var policy = PasswordPolicy.Create(
            req.Name, req.MinLength, req.RequireUppercase, req.RequireLowercase,
            req.RequireDigit, req.RequireSpecialChar, req.MaxAgeDays,
            req.HistoryCount, req.MaxFailedAttempts, req.LockoutDurationMinutes, req.IsDefault);

        await _repository.CreateAsync(policy, ct);

        await Send.OkAsync(new CreatePasswordPolicyResponse
        {
            Id = policy.Id,
            Name = policy.Name
        }, ct);
    }
}

public class CreatePasswordPolicyRequest
{
    public string Name { get; set; } = string.Empty;
    public int MinLength { get; set; } = 8;
    public bool RequireUppercase { get; set; } = true;
    public bool RequireLowercase { get; set; } = true;
    public bool RequireDigit { get; set; } = true;
    public bool RequireSpecialChar { get; set; } = true;
    public int? MaxAgeDays { get; set; }
    public int? HistoryCount { get; set; }
    public int? MaxFailedAttempts { get; set; }
    public int? LockoutDurationMinutes { get; set; }
    public bool IsDefault { get; set; }
}

public class CreatePasswordPolicyResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
