using FastEndpoints;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Api.Endpoints.v1.Ldap;

public class CreateLdapConfigurationEndpoint : Endpoint<CreateLdapConfigurationRequest, CreateLdapConfigurationResponse>
{
    private readonly ILdapConfigurationRepository _repository;
    public CreateLdapConfigurationEndpoint(ILdapConfigurationRepository repository) => _repository = repository;

    public override void Configure()
    {
        Post("/api/v1/ldap/configurations");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateLdapConfigurationRequest req, CancellationToken ct)
    {
        var config = LdapConfiguration.Create(
            req.ServerUrl, req.Port, req.BaseDn, req.BindDn, req.BindPassword,
            req.UserSearchBase, req.UserSearchFilter, req.GroupSearchBase,
            req.GroupSearchFilter, req.UseSsl);

        await _repository.CreateAsync(config, ct);

        await Send.OkAsync(new CreateLdapConfigurationResponse
        {
            Id = config.Id,
            ServerUrl = config.ServerUrl
        }, ct);
    }
}

public class CreateLdapConfigurationRequest
{
    public string ServerUrl { get; set; } = string.Empty;
    public int Port { get; set; } = 389;
    public string BaseDn { get; set; } = string.Empty;
    public string BindDn { get; set; } = string.Empty;
    public string BindPassword { get; set; } = string.Empty;
    public string UserSearchBase { get; set; } = string.Empty;
    public string UserSearchFilter { get; set; } = "(uid={0})";
    public string GroupSearchBase { get; set; } = string.Empty;
    public string GroupSearchFilter { get; set; } = "(member={0})";
    public bool UseSsl { get; set; }
}

public class CreateLdapConfigurationResponse
{
    public Guid Id { get; set; }
    public string ServerUrl { get; set; } = string.Empty;
}
