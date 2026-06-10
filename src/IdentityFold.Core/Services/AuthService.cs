using IdentityFold.Core.Entities;
using IdentityFold.Core.Enums;
using IdentityFold.Core.Interfaces.Repositories;
using IdentityFold.Core.Interfaces.Services;

namespace IdentityFold.Core.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepo;
    public AuthService(IUserRepository userRepo) => _userRepo = userRepo;

    public async Task<User?> ValidateCredentialsAsync(string username, string password)
    {
        var user = await _userRepo.FindByUsernameAsync(username);
        if (user is null) return null;
        if (user.Status != UserStatus.Active) return null;
        if (user.LockoutUntil.HasValue && user.LockoutUntil > DateTime.UtcNow) return null;

        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            await _userRepo.IncrementFailedLoginAsync(user.Id);
            user.FailedLoginCount++;
            if (user.FailedLoginCount >= 5)
            {
                user.Status = UserStatus.Locked;
                user.LockoutUntil = DateTime.UtcNow.AddMinutes(30);
                await _userRepo.UpdateAsync(user);
            }
            return null;
        }

        await _userRepo.ResetFailedLoginAsync(user.Id);
        return user;
    }

    public string HashPassword(string password) => BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
}
