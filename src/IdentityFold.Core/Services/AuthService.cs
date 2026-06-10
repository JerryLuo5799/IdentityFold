using IdentityFold.Core.Entities;
using IdentityFold.Core.Enums;
using IdentityFold.Core.Interfaces.Repositories;
using IdentityFold.Core.Interfaces.Services;

namespace IdentityFold.Core.Services;

public class AuthService : IAuthService
{
    private const int MaxFailedAttempts = 5;
    private const int LockoutDurationMinutes = 30;

    private readonly IUserRepository _userRepo;
    public AuthService(IUserRepository userRepo) => _userRepo = userRepo;

    public async Task<User?> ValidateCredentialsAsync(string username, string password)
    {
        var user = await _userRepo.FindByUsernameAsync(username);
        if (user is null) return null;
        if (user.Status == UserStatus.Disabled) return null;
        if (user.LockoutUntil.HasValue && user.LockoutUntil > DateTime.UtcNow) return null;

        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            await _userRepo.IncrementFailedLoginAsync(user.Id);
            // Repository increments the DB count; we also track in-memory for immediate lock decision
            user.FailedLoginCount++;
            if (user.FailedLoginCount >= MaxFailedAttempts)
            {
                user.Status = UserStatus.Locked;
                user.LockoutUntil = DateTime.UtcNow.AddMinutes(LockoutDurationMinutes);
                await _userRepo.UpdateAsync(user);
            }
            return null;
        }

        await _userRepo.ResetFailedLoginAsync(user.Id);
        return user;
    }

    public string HashPassword(string password) => BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
}
