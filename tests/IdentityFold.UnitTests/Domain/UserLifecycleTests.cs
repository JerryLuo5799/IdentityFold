using FluentAssertions;
using IdentityFold.Domain.Entities;
using Xunit;

namespace IdentityFold.UnitTests.Domain;

public class UserLifecycleTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateLifecycle()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var lifecycle = UserLifecycle.Create(userId);

        // Assert
        lifecycle.Should().NotBeNull();
        lifecycle.UserId.Should().Be(userId);
        lifecycle.Status.Should().Be("Active");
        lifecycle.OnboardedAt.Should().NotBeNull();
        lifecycle.LastLoginAt.Should().BeNull();
        lifecycle.OffboardedAt.Should().BeNull();
        lifecycle.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void RecordLogin_ShouldUpdateLastLoginAt()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var lifecycle = UserLifecycle.Create(userId);

        // Act
        lifecycle.RecordLogin();

        // Assert
        lifecycle.LastLoginAt.Should().NotBeNull();
        lifecycle.LastLoginAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void SetOnLeave_ShouldUpdateStatusAndDelegateUserId()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var delegateUserId = Guid.NewGuid();
        var lifecycle = UserLifecycle.Create(userId);

        // Act
        lifecycle.SetOnLeave(delegateUserId);

        // Assert
        lifecycle.Status.Should().Be("OnLeave");
        lifecycle.DelegateUserId.Should().Be(delegateUserId);
    }

    [Fact]
    public void SetActive_ShouldUpdateStatusAndClearDelegateUserId()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var delegateUserId = Guid.NewGuid();
        var lifecycle = UserLifecycle.Create(userId);
        lifecycle.SetOnLeave(delegateUserId);

        // Act
        lifecycle.SetActive();

        // Assert
        lifecycle.Status.Should().Be("Active");
        lifecycle.DelegateUserId.Should().BeNull();
    }

    [Fact]
    public void SetOffboarded_ShouldUpdateStatusAndReason()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var lifecycle = UserLifecycle.Create(userId);
        var reason = "离职";

        // Act
        lifecycle.SetOffboarded(reason);

        // Assert
        lifecycle.Status.Should().Be("Offboarded");
        lifecycle.OffboardedAt.Should().NotBeNull();
        lifecycle.OffboardReason.Should().Be(reason);
    }
}
