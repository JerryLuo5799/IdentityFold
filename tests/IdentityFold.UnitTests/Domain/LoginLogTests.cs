using FluentAssertions;
using IdentityFold.Domain.Entities;
using Xunit;

namespace IdentityFold.UnitTests.Domain;

public class LoginLogTests
{
    [Fact]
    public void CreateSuccess_WithValidData_ShouldCreateLoginLog()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var email = "test@example.com";
        var ipAddress = "192.168.1.1";
        var userAgent = "Mozilla/5.0";

        // Act
        var log = LoginLog.CreateSuccess(userId, email, ipAddress, userAgent);

        // Assert
        log.Should().NotBeNull();
        log.UserId.Should().Be(userId);
        log.Email.Should().Be(email);
        log.IpAddress.Should().Be(ipAddress);
        log.UserAgent.Should().Be(userAgent);
        log.IsSuccess.Should().BeTrue();
        log.FailureReason.Should().BeNull();
        log.LoginTime.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void CreateFailure_WithValidData_ShouldCreateLoginLog()
    {
        // Arrange
        var email = "test@example.com";
        var ipAddress = "192.168.1.1";
        var userAgent = "Mozilla/5.0";
        var failureReason = "密码错误";

        // Act
        var log = LoginLog.CreateFailure(email, ipAddress, userAgent, failureReason);

        // Assert
        log.Should().NotBeNull();
        log.UserId.Should().BeNull();
        log.Email.Should().Be(email);
        log.IpAddress.Should().Be(ipAddress);
        log.UserAgent.Should().Be(userAgent);
        log.IsSuccess.Should().BeFalse();
        log.FailureReason.Should().Be(failureReason);
        log.LoginTime.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }
}
