using System.Security.Cryptography;
using IdentityFold.Domain.Enums;
using IdentityFold.Domain.Exceptions;

namespace IdentityFold.Domain.Entities;

public class OidcClient
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string ClientId { get; private set; } = string.Empty;
    public string ClientSecret { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? Icon { get; private set; }
    public OidcClientStatus Status { get; private set; }
    public string[] RedirectUris { get; private set; } = Array.Empty<string>();
    public int AccessTokenLifetime { get; private set; } = 3600;
    public int RefreshTokenLifetime { get; private set; } = 2592000;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private OidcClient() { }

    public static OidcClient Create(string name, string clientId, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("应用名称不能为空");

        if (name.Length > 100)
            throw new DomainException("应用名称长度不能超过100个字符");

        if (string.IsNullOrWhiteSpace(clientId))
            throw new DomainException("客户端ID不能为空");

        if (clientId.Length > 100)
            throw new DomainException("客户端ID长度不能超过100个字符");

        if (description?.Length > 500)
            throw new DomainException("应用描述长度不能超过500个字符");

        return new OidcClient
        {
            Id = Guid.NewGuid(),
            Name = name,
            ClientId = clientId,
            ClientSecret = GenerateClientSecret(),
            Description = description,
            Status = OidcClientStatus.Active,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Disable()
    {
        Status = OidcClientStatus.Disabled;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Enable()
    {
        Status = OidcClientStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetRedirectUris(params string[] uris)
    {
        foreach (var uri in uris)
        {
            if (!Uri.TryCreate(uri, UriKind.Absolute, out _))
                throw new DomainException($"无效的重定向URI: {uri}");
        }

        RedirectUris = uris;
        UpdatedAt = DateTime.UtcNow;
    }

    private static string GenerateClientSecret()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToBase64String(bytes);
    }
}
