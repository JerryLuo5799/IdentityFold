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
        // Arrange
        var name = "技术部";
        var code = "TECH";

        // Act
        var dept = Department.Create(name, code);

        // Assert
        dept.Should().NotBeNull();
        dept.Name.Should().Be(name);
        dept.Code.Should().Be(code);
        dept.ParentId.Should().BeNull();
    }

    [Fact]
    public void Create_WithParent_ShouldSetParentId()
    {
        // Arrange
        var parent = Department.Create("总公司", "ROOT");
        var name = "技术部";
        var code = "TECH";

        // Act
        var dept = Department.Create(name, code, parent.Id);

        // Assert
        dept.ParentId.Should().Be(parent.Id);
    }

    [Fact]
    public void AddChild_ShouldAddChildDepartment()
    {
        // Arrange
        var parent = Department.Create("总公司", "ROOT");
        var child = Department.Create("技术部", "TECH");

        // Act
        parent.AddChild(child);

        // Assert
        parent.Children.Should().Contain(child);
        child.ParentId.Should().Be(parent.Id);
    }
}
