using FluentAssertions;
using IdentityFold.Domain.Enums;
using IdentityFold.Domain.Exceptions;
using Xunit;

namespace IdentityFold.UnitTests.Domain;

public class ApplicationTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateApplication()
    {
        // Arrange
        var name = "测试应用";
        var clientId = "test-app";
        var description = "测试应用描述";

        // Act
        var app = IdentityFold.Domain.Entities.Application.Create(name, clientId, description);

        // Assert
        app.Should().NotBeNull();
        app.Name.Should().Be(name);
        app.ClientId.Should().Be(clientId);
        app.Description.Should().Be(description);
        app.Status.Should().Be(ApplicationStatus.Active);
        app.ClientSecret.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Disable_ShouldSetStatusToDisabled()
    {
        // Arrange
        var app = IdentityFold.Domain.Entities.Application.Create("测试应用", "test-app", "desc");

        // Act
        app.Disable();

        // Assert
        app.Status.Should().Be(ApplicationStatus.Disabled);
    }
}
