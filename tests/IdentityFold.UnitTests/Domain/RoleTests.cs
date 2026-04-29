using FluentAssertions;
using IdentityFold.Domain.Entities;
using IdentityFold.Domain.Exceptions;
using Xunit;

namespace IdentityFold.UnitTests.Domain;

public class RoleTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateRole()
    {
        // Arrange
        var name = "管理员";
        var code = "admin";
        var description = "系统管理员角色";

        // Act
        var role = Role.Create(name, code, description);

        // Assert
        role.Should().NotBeNull();
        role.Name.Should().Be(name);
        role.Code.Should().Be(code);
        role.Description.Should().Be(description);
        role.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrowDomainException()
    {
        // Act
        var act = () => Role.Create("", "admin", "desc");

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("角色名称不能为空");
    }

    [Fact]
    public void AddPermission_ShouldAddPermissionToRole()
    {
        // Arrange
        var role = Role.Create("管理员", "admin", "desc");
        var permission = Permission.Create("用户管理", "user.manage", "管理用户");

        // Act
        role.AddPermission(permission);

        // Assert
        role.Permissions.Should().Contain(permission);
    }

    [Fact]
    public void RemovePermission_ShouldRemovePermissionFromRole()
    {
        // Arrange
        var role = Role.Create("管理员", "admin", "desc");
        var permission = Permission.Create("用户管理", "user.manage", "管理用户");
        role.AddPermission(permission);

        // Act
        role.RemovePermission(permission);

        // Assert
        role.Permissions.Should().NotContain(permission);
    }
}
