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

        if (user.LockoutUntil.HasValue)
        {
            if (user.LockoutUntil > DateTime.UtcNow)
                return null;
            // Lockout expired — auto-unlock
            user.Status = UserStatus.Active;
            user.LockoutUntil = null;
            user.FailedLoginCount = 0;
            await _userRepo.UpdateAsync(user);
        }

        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            var updatedUser = await _userRepo.IncrementFailedLoginAsync(user.Id);
            if (updatedUser != null && updatedUser.FailedLoginCount >= MaxFailedAttempts)
            {
                updatedUser.Status = UserStatus.Locked;
                updatedUser.LockoutUntil = DateTime.UtcNow.AddMinutes(LockoutDurationMinutes);
                await _userRepo.UpdateAsync(updatedUser);
            }
            return null;
        }

        await _userRepo.ResetFailedLoginAsync(user.Id);
        return user;
    }

    public string HashPassword(string password) => BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
}
