using FluentAssertions;
using FluentValidation;
using IdentityFold.Application.Common.Behaviors;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Application.Common.Models;
using IdentityFold.Application.Features.Users;
using MediatR;
using Moq;
using Xunit;

namespace IdentityFold.UnitTests.Application;

public class CreateUserTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;

    public CreateUserTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
    }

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
    public async Task Handler_Success_ShouldCreateUser()
    {
        // Arrange
        _userRepositoryMock
            .Setup(r => r.ExistsByEmailAsync("test@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _userRepositoryMock
            .Setup(r => r.InsertAsync(It.IsAny<IdentityFold.Domain.Entities.User>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Guid.NewGuid());

        var handler = new CreateUser.Handler(_userRepositoryMock.Object);
        var command = new CreateUser.Command("testuser", "test@example.com", "13800138000");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();
        _userRepositoryMock.Verify(r => r.InsertAsync(It.IsAny<IdentityFold.Domain.Entities.User>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handler_DuplicateEmail_ShouldFail()
    {
        // Arrange
        _userRepositoryMock
            .Setup(r => r.ExistsByEmailAsync("duplicate@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = new CreateUser.Handler(_userRepositoryMock.Object);
        var command = new CreateUser.Command("testuser", "duplicate@example.com", "13800138000");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("邮箱已存在");
        _userRepositoryMock.Verify(r => r.InsertAsync(It.IsAny<IdentityFold.Domain.Entities.User>(), It.IsAny<CancellationToken>()), Times.Never);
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

    [Fact]
    public async Task Validator_Should_FailForEmptyEmail()
    {
        // Arrange
        var validator = new CreateUser.Validator();
        var command = new CreateUser.Command("testuser", "", "13800138000");

        // Act
        var result = await validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }

    [Fact]
    public async Task Validator_Should_PassForValidCommand()
    {
        // Arrange
        var validator = new CreateUser.Validator();
        var command = new CreateUser.Command("testuser", "test@example.com", "13800138000");

        // Act
        var result = await validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public async Task ValidationBehavior_Should_ThrowOnInvalidRequest()
    {
        // Arrange
        var validator = new CreateUser.Validator();
        var validators = new List<IValidator<CreateUser.Command>> { validator };
        var behavior = new ValidationBehavior<CreateUser.Command, Result<Guid>>(validators);

        var invalidCommand = new CreateUser.Command("", "", null);

        // Act
        Func<Task> act = () => behavior.Handle(invalidCommand, ct => Task.FromResult(Result<Guid>.Ok(Guid.NewGuid())), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ValidationException>();
    }
}
