using FluentAssertions;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Enums;
using IdentityFold.Core.Interfaces.Repositories;
using IdentityFold.Core.Services;
using NSubstitute;

namespace IdentityFold.Core.Tests.Services;

public class AuthServiceLockoutTests
{
    private readonly IUserRepository _repo = Substitute.For<IUserRepository>();
    private readonly AuthService _sut;

    public AuthServiceLockoutTests() => _sut = new AuthService(_repo);

    [Fact]
    public async Task ValidateCredentials_WhenAccountLocked_ReturnsNull()
    {
        var user = new User
        {
            Id = 1,
            Username = "lockeduser",
            Status = UserStatus.Locked,
            LockoutUntil = DateTime.UtcNow.AddMinutes(15),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("correct")
        };
        _repo.FindByUsernameAsync("lockeduser").Returns(user);

        var result = await _sut.ValidateCredentialsAsync("lockeduser", "correct");

        result.Should().BeNull();
    }

    [Fact]
    public async Task ValidateCredentials_WhenPasswordWrong_IncrementsFailedCount()
    {
        var user = new User
        {
            Id = 2,
            Username = "testuser",
            Status = UserStatus.Active,
            FailedLoginCount = 0,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("correct")
        };
        _repo.FindByUsernameAsync("testuser").Returns(user);

        await _sut.ValidateCredentialsAsync("testuser", "wrong");

        await _repo.Received(1).IncrementFailedLoginAsync(2);
    }

    [Fact]
    public async Task ValidateCredentials_AfterMaxFailures_LocksAccount()
    {
        var user = new User
        {
            Id = 3,
            Username = "almostlocked",
            Status = UserStatus.Active,
            FailedLoginCount = 4,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("correct")
        };
        _repo.FindByUsernameAsync("almostlocked").Returns(user);

        await _sut.ValidateCredentialsAsync("almostlocked", "wrong");

        await _repo.Received(1).IncrementFailedLoginAsync(3);
        await _repo.Received(1).UpdateAsync(Arg.Is<User>(u =>
            u.Id == 3 &&
            u.Status == UserStatus.Locked &&
            u.LockoutUntil.HasValue &&
            u.LockoutUntil.Value > DateTime.UtcNow.AddMinutes(29) &&
            u.LockoutUntil.Value <= DateTime.UtcNow.AddMinutes(31)));
    }

    [Fact]
    public async Task ValidateCredentials_WhenCorrect_ResetsFailedCount()
    {
        var user = new User
        {
            Id = 4,
            Username = "gooduser",
            Status = UserStatus.Active,
            FailedLoginCount = 2,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("correct")
        };
        _repo.FindByUsernameAsync("gooduser").Returns(user);

        await _sut.ValidateCredentialsAsync("gooduser", "correct");

        await _repo.Received(1).ResetFailedLoginAsync(4);
    }
}
