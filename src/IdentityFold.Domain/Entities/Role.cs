using IdentityFold.Domain.Exceptions;

namespace IdentityFold.Domain.Entities;

public class Role
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsGlobal { get; private set; }
    public Guid? ApplicationId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private readonly List<Permission> _permissions = new();
    public IReadOnlyCollection<Permission> Permissions => _permissions.AsReadOnly();

    private Role() { }

    public static Role Create(string name, string code, string? description, bool isGlobal = true, Guid? applicationId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("角色名称不能为空");

        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("角色编码不能为空");

        return new Role
        {
            Id = Guid.NewGuid(),
            Name = name,
            Code = code,
            Description = description,
            IsGlobal = isGlobal,
            ApplicationId = applicationId,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void AddPermission(Permission permission)
    {
        if (!_permissions.Contains(permission))
        {
            _permissions.Add(permission);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void RemovePermission(Permission permission)
    {
        if (_permissions.Remove(permission))
        {
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
