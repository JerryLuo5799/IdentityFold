using FluentAssertions;
using IdentityFold.Domain.Entities;
using IdentityFold.Domain.Exceptions;
using Xunit;

namespace IdentityFold.UnitTests.Domain;

public class DepartmentTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateDepartment()
    {
        var name = "技术部";
        var code = "TECH";

        var dept = Department.Create(name, code);

        dept.Should().NotBeNull();
        dept.Name.Should().Be(name);
        dept.Code.Should().Be(code);
        dept.ParentId.Should().BeNull();
        dept.Id.Should().NotBeEmpty();
        dept.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Create_WithParent_ShouldSetParentId()
    {
        var parent = Department.Create("总公司", "ROOT");
        var name = "技术部";
        var code = "TECH";

        var dept = Department.Create(name, code, parent.Id);

        dept.ParentId.Should().Be(parent.Id);
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrowDomainException()
    {
        var act = () => Department.Create("", "TECH");

        act.Should().Throw<DomainException>()
            .WithMessage("部门名称不能为空");
    }

    [Fact]
    public void Create_WithWhitespaceName_ShouldThrowDomainException()
    {
        var act = () => Department.Create("   ", "TECH");

        act.Should().Throw<DomainException>()
            .WithMessage("部门名称不能为空");
    }

    [Fact]
    public void Create_WithNameExceedingMaxLength_ShouldThrowDomainException()
    {
        var longName = new string('a', 101);

        var act = () => Department.Create(longName, "TECH");

        act.Should().Throw<DomainException>()
            .WithMessage("部门名称长度不能超过100个字符");
    }

    [Fact]
    public void Create_WithEmptyCode_ShouldThrowDomainException()
    {
        var act = () => Department.Create("技术部", "");

        act.Should().Throw<DomainException>()
            .WithMessage("部门编码不能为空");
    }

    [Fact]
    public void Create_WithWhitespaceCode_ShouldThrowDomainException()
    {
        var act = () => Department.Create("技术部", "   ");

        act.Should().Throw<DomainException>()
            .WithMessage("部门编码不能为空");
    }

    [Fact]
    public void Create_WithCodeExceedingMaxLength_ShouldThrowDomainException()
    {
        var longCode = new string('b', 101);

        var act = () => Department.Create("技术部", longCode);

        act.Should().Throw<DomainException>()
            .WithMessage("部门编码长度不能超过100个字符");
    }

    [Fact]
    public void AddChild_ShouldAddChildDepartment()
    {
        var parent = Department.Create("总公司", "ROOT");
        var child = Department.Create("技术部", "TECH");

        parent.AddChild(child);

        parent.Children.Should().Contain(child);
        child.ParentId.Should().Be(parent.Id);
        parent.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void AddChild_WithDuplicateChild_ShouldThrowDomainException()
    {
        var parent = Department.Create("总公司", "ROOT");
        var child = Department.Create("技术部", "TECH");
        parent.AddChild(child);

        var act = () => parent.AddChild(child);

        act.Should().Throw<DomainException>()
            .WithMessage("子部门已存在");
    }

    [Fact]
    public void AddChild_WithMultipleChildren_ShouldAddAll()
    {
        var parent = Department.Create("总公司", "ROOT");
        var child1 = Department.Create("技术部", "TECH");
        var child2 = Department.Create("市场部", "MKT");

        parent.AddChild(child1);
        parent.AddChild(child2);

        parent.Children.Should().HaveCount(2);
        parent.Children.Should().Contain(child1);
        parent.Children.Should().Contain(child2);
    }

    [Fact]
    public void SetManager_WithValidUserId_ShouldSetManager()
    {
        var dept = Department.Create("技术部", "TECH");

        dept.SetManager("user-123");

        dept.ManagerId.Should().Be("user-123");
        dept.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void SetManager_WithEmptyUserId_ShouldThrowDomainException()
    {
        var dept = Department.Create("技术部", "TECH");

        var act = () => dept.SetManager("");

        act.Should().Throw<DomainException>()
            .WithMessage("管理者ID不能为空");
    }

    [Fact]
    public void SetManager_WithWhitespaceUserId_ShouldThrowDomainException()
    {
        var dept = Department.Create("技术部", "TECH");

        var act = () => dept.SetManager("   ");

        act.Should().Throw<DomainException>()
            .WithMessage("管理者ID不能为空");
    }
}
