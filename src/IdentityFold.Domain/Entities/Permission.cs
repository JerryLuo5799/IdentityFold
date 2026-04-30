using IdentityFold.Domain.Exceptions;

namespace IdentityFold.Domain.Entities;

public class Permission
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Guid? ApplicationId { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Permission() { }

    public static Permission Create(string name, string code, string? description, Guid? applicationId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("权限名称不能为空");

        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("权限编码不能为空");

        return new Permission
        {
            Id = Guid.NewGuid(),
            Name = name,
            Code = code,
            Description = description,
            ApplicationId = applicationId,
            CreatedAt = DateTime.UtcNow
        };
    }
}
