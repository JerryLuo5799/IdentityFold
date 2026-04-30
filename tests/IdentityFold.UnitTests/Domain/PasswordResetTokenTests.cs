using FluentAssertions;
using IdentityFold.Domain.Entities;
using Xunit;

namespace IdentityFold.UnitTests.Domain;

public class PasswordResetTokenTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateToken()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var expiry = TimeSpan.FromHours(24);

        // Act
        var token = PasswordResetToken.Create(userId, expiry);

        // Assert
        token.Should().NotBeNull();
        token.UserId.Should().Be(userId);
        token.Token.Should().NotBeNullOrEmpty();
        token.Token.Length.Should().Be(64); // GUID without hyphens * 2
        token.IsExpired.Should().BeFalse();
        token.IsUsed.Should().BeFalse();
        token.ExpiresAt.Should().BeAfter(DateTime.UtcNow);
        token.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void IsExpired_WhenExpired_ShouldReturnTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var expiry = TimeSpan.FromSeconds(-1); // Already expired
        var token = PasswordResetToken.Create(userId, expiry);

        // Act
        var isExpired = token.IsExpired;

        // Assert
        isExpired.Should().BeTrue();
    }

    [Fact]
    public void MarkAsUsed_ShouldSetIsUsedToTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var expiry = TimeSpan.FromHours(24);
        var token = PasswordResetToken.Create(userId, expiry);

        // Act
        token.MarkAsUsed();

        // Assert
        token.IsUsed.Should().BeTrue();
    }
}
