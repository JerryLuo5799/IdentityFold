using FluentAssertions;
using IdentityFold.Domain.Entities;
using IdentityFold.Domain.Enums;
using IdentityFold.Domain.Exceptions;

namespace IdentityFold.UnitTests.Domain;

public class UserTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateUser()
    {
        // Arrange
        var username = "testuser";
        var email = "test@example.com";
        var phone = "13800138000";

        // Act
        var user = User.Create(username, email, phone);

        // Assert
        user.Should().NotBeNull();
        user.Username.Should().Be(username);
        user.Email.Should().Be(email);
        user.Phone.Should().Be(phone);
        user.Status.Should().Be(UserStatus.Active);
        user.Id.Should().NotBeEmpty();
        user.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Create_WithEmptyUsername_ShouldThrowDomainException()
    {
        // Arrange
        var username = "";
        var email = "test@example.com";
        var phone = "13800138000";

        // Act
        var act = () => User.Create(username, email, phone);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("用户名不能为空");
    }

    [Fact]
    public void Create_WithInvalidEmail_ShouldThrowDomainException()
    {
        // Arrange
        var username = "testuser";
        var email = "invalid-email";
        var phone = "13800138000";

        // Act
        var act = () => User.Create(username, email, phone);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("邮箱格式不正确");
    }

    [Fact]
    public void Disable_ShouldSetStatusToDisabled()
    {
        // Arrange
        var user = User.Create("testuser", "test@example.com", "13800138000");

        // Act
        user.Disable();

        // Assert
        user.Status.Should().Be(UserStatus.Disabled);
        user.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void Enable_ShouldSetStatusToActive()
    {
        // Arrange
        var user = User.Create("testuser", "test@example.com", "13800138000");
        user.Disable();

        // Act
        user.Enable();

        // Assert
        user.Status.Should().Be(UserStatus.Active);
    }

    [Fact]
    public void Disable_WhenAlreadyDisabled_ShouldThrowDomainException()
    {
        // Arrange
        var user = User.Create("testuser", "test@example.com", "13800138000");
        user.Disable();

        // Act
        var act = () => user.Disable();

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("用户已禁用");
    }

    [Fact]
    public void Enable_WhenAlreadyActive_ShouldThrowDomainException()
    {
        // Arrange
        var user = User.Create("testuser", "test@example.com", "13800138000");

        // Act
        var act = () => user.Enable();

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("用户已启用");
    }

    [Fact]
    public void SetPassword_WithValidHash_ShouldSetPasswordHash()
    {
        // Arrange
        var user = User.Create("testuser", "test@example.com", "13800138000");
        var passwordHash = "hashed_password_123";

        // Act
        user.SetPassword(passwordHash);

        // Assert
        user.PasswordHash.Should().Be(passwordHash);
        user.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void SetPassword_WithEmptyString_ShouldThrowDomainException()
    {
        // Arrange
        var user = User.Create("testuser", "test@example.com", "13800138000");

        // Act
        var act = () => user.SetPassword("");

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("密码哈希不能为空");
    }

    [Fact]
    public void SetPassword_WithNull_ShouldThrowDomainException()
    {
        // Arrange
        var user = User.Create("testuser", "test@example.com", "13800138000");

        // Act
        var act = () => user.SetPassword(null!);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("密码哈希不能为空");
    }
}
