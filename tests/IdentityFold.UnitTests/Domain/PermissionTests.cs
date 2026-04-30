using FluentAssertions;
using IdentityFold.Domain.Entities;
using IdentityFold.Domain.Exceptions;
using Xunit;

namespace IdentityFold.UnitTests.Domain;

public class PermissionTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreatePermission()
    {
        // Arrange
        var name = "查看用户";
        var code = "user.view";
        var description = "查看用户信息";

        // Act
        var permission = Permission.Create(name, code, description);

        // Assert
        permission.Should().NotBeNull();
        permission.Name.Should().Be(name);
        permission.Code.Should().Be(code);
        permission.Description.Should().Be(description);
        permission.Id.Should().NotBeEmpty();
        permission.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrowDomainException()
    {
        // Arrange
        var name = "";
        var code = "user.view";

        // Act
        var act = () => Permission.Create(name, code, null);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("权限名称不能为空");
    }

    [Fact]
    public void Create_WithEmptyCode_ShouldThrowDomainException()
    {
        // Arrange
        var name = "查看用户";
        var code = "";

        // Act
        var act = () => Permission.Create(name, code, null);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("权限编码不能为空");
    }

    [Fact]
    public void Create_WithApplicationId_ShouldSetApplicationId()
    {
        // Arrange
        var name = "查看用户";
        var code = "user.view";
        var applicationId = Guid.NewGuid();

        // Act
        var permission = Permission.Create(name, code, null, applicationId);

        // Assert
        permission.ApplicationId.Should().Be(applicationId);
    }
}
