using FluentAssertions;
using IdentityFold.Application.Features.Users;
using MediatR;
using Moq;
using Xunit;

namespace IdentityFold.UnitTests.Application;

public class CreateUserTests
{
    [Fact]
    public void Command_Should_BeValid()
    {
        // Arrange
        var command = new CreateUser.Command(
            "testuser",
            "test@example.com",
            "13800138000"
        );

        // Assert
        command.Username.Should().Be("testuser");
        command.Email.Should().Be("test@example.com");
        command.Phone.Should().Be("13800138000");
    }

    [Fact]
    public async Task Validator_Should_FailForEmptyUsername()
    {
        // Arrange
        var validator = new CreateUser.Validator();
        var command = new CreateUser.Command("", "test@example.com", "13800138000");

        // Act
        var result = await validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Username");
    }

    [Fact]
    public async Task Validator_Should_FailForInvalidEmail()
    {
        // Arrange
        var validator = new CreateUser.Validator();
        var command = new CreateUser.Command("testuser", "invalid-email", "13800138000");

        // Act
        var result = await validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }
}
