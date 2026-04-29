using IdentityFold.Domain.Exceptions;

namespace IdentityFold.Domain.Entities;

public class Department
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public Guid? ParentId { get; private set; }
    public string? ManagerId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private readonly List<Department> _children = new();
    public IReadOnlyCollection<Department> Children => _children.AsReadOnly();

    private Department() { }

    public static Department Create(string name, string code, Guid? parentId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("部门名称不能为空");

        if (name.Length > 100)
            throw new DomainException("部门名称长度不能超过100个字符");

        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("部门编码不能为空");

        if (code.Length > 100)
            throw new DomainException("部门编码长度不能超过100个字符");

        return new Department
        {
            Id = Guid.NewGuid(),
            Name = name,
            Code = code,
            ParentId = parentId,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void AddChild(Department child)
    {
        if (_children.Any(c => c.Id == child.Id))
            throw new DomainException("子部门已存在");

        child.ParentId = Id;
        _children.Add(child);
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetManager(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new DomainException("管理者ID不能为空");

        ManagerId = userId;
        UpdatedAt = DateTime.UtcNow;
    }
}
