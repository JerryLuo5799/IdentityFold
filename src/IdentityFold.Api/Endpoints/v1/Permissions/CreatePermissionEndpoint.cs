using FastEndpoints;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.Permissions;

public class CreatePermissionEndpoint : Endpoint<CreatePermissionRequest, CreatePermissionResponse>
{
    private readonly IPermissionRepository _permissionRepository;

    public CreatePermissionEndpoint(IPermissionRepository permissionRepository)
    {
        _permissionRepository = permissionRepository;
    }

    public override void Configure()
    {
        Post("/api/v1/permissions");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreatePermissionRequest req, CancellationToken ct)
    {
        var permission = Permission.Create(req.Name, req.Code, req.Description, req.ApplicationId);
        await _permissionRepository.CreateAsync(permission, ct);

        await Send.OkAsync(new CreatePermissionResponse
        {
            Id = permission.Id,
            Name = permission.Name,
            Code = permission.Code
        }, ct);
    }
}

public class CreatePermissionRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? ApplicationId { get; set; }
}

public class CreatePermissionResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}
