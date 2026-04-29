using IdentityFold.Domain.Enums;
using IdentityFold.Domain.Exceptions;

namespace IdentityFold.Domain.Entities;

public class Application
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string ClientId { get; private set; } = string.Empty;
    public string ClientSecret { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? Icon { get; private set; }
    public ApplicationStatus Status { get; private set; }
    public string[] RedirectUris { get; private set; } = Array.Empty<string>();
    public int AccessTokenLifetime { get; private set; } = 3600;
    public int RefreshTokenLifetime { get; private set; } = 2592000;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Application() { }

    public static Application Create(string name, string clientId, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("应用名称不能为空");

        if (string.IsNullOrWhiteSpace(clientId))
            throw new DomainException("客户端ID不能为空");

        return new Application
        {
            Id = Guid.NewGuid(),
            Name = name,
            ClientId = clientId,
            ClientSecret = GenerateClientSecret(),
            Description = description,
            Status = ApplicationStatus.Active,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Disable()
    {
        Status = ApplicationStatus.Disabled;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Enable()
    {
        Status = ApplicationStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetRedirectUris(params string[] uris)
    {
        RedirectUris = uris;
        UpdatedAt = DateTime.UtcNow;
    }

    private static string GenerateClientSecret()
    {
        return Convert.ToBase64String(Guid.NewGuid().ToByteArray());
    }
}
