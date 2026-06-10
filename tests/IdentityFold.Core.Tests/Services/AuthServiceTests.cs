using FluentAssertions;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Enums;
using IdentityFold.Core.Interfaces.Repositories;
using IdentityFold.Core.Services;
using NSubstitute;

namespace IdentityFold.Core.Tests.Services;

public class AuthServiceTests
{
    private readonly IUserRepository _repo = Substitute.For<IUserRepository>();
    private readonly AuthService _sut;

    public AuthServiceTests() => _sut = new AuthService(_repo);

    [Fact]
    public async Task ValidateCredentials_UserNotFound_ReturnsNull()
    {
        _repo.FindByUsernameAsync("nobody").Returns((User?)null);
        (await _sut.ValidateCredentialsAsync("nobody", "pass")).Should().BeNull();
    }

    [Fact]
    public async Task ValidateCredentials_UserDisabled_ReturnsNull()
    {
        var user = new User { Status = UserStatus.Disabled,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("pass") };
        _repo.FindByUsernameAsync("test").Returns(user);
        (await _sut.ValidateCredentialsAsync("test", "pass")).Should().BeNull();
    }

    [Fact]
    public async Task ValidateCredentials_WrongPassword_ReturnsNull()
    {
        var user = new User { Status = UserStatus.Active,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("correct") };
        _repo.FindByUsernameAsync("test").Returns(user);
        (await _sut.ValidateCredentialsAsync("test", "wrong")).Should().BeNull();
    }

    [Fact]
    public async Task ValidateCredentials_Locked_ReturnsNull()
    {
        var user = new User { Status = UserStatus.Active,
            LockoutUntil = DateTime.UtcNow.AddHours(1),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("pass") };
        _repo.FindByUsernameAsync("test").Returns(user);
        (await _sut.ValidateCredentialsAsync("test", "pass")).Should().BeNull();
    }

    [Fact]
    public async Task ValidateCredentials_ValidCredentials_ReturnsUser()
    {
        var user = new User { Id = 1, Username = "admin", Status = UserStatus.Active,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123") };
        _repo.FindByUsernameAsync("admin").Returns(user);
        var result = await _sut.ValidateCredentialsAsync("admin", "Admin@123");
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
    }
}
