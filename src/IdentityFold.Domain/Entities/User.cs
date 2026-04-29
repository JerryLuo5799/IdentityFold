using System.Text.RegularExpressions;
using IdentityFold.Domain.Enums;
using IdentityFold.Domain.Exceptions;

namespace IdentityFold.Domain.Entities;

public class User
{
    private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public Guid Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public string? PasswordHash { get; private set; }
    public UserStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private User() { }

    public static User Create(string username, string email, string? phone)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new DomainException("用户名不能为空");

        if (!IsValidEmail(email))
            throw new DomainException("邮箱格式不正确");

        return new User
        {
            Id = Guid.NewGuid(),
            Username = username,
            Email = email,
            Phone = phone,
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Disable()
    {
        if (Status == UserStatus.Disabled)
            throw new DomainException("用户已禁用");
        if (Status == UserStatus.Locked)
            throw new DomainException("用户已锁定，无法禁用");

        Status = UserStatus.Disabled;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Enable()
    {
        if (Status == UserStatus.Active)
            throw new DomainException("用户已启用");
        if (Status == UserStatus.Locked)
            throw new DomainException("用户已锁定，无法启用");

        Status = UserStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetPassword(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("密码哈希不能为空");

        PasswordHash = passwordHash;
        UpdatedAt = DateTime.UtcNow;
    }

    private static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        return EmailRegex.IsMatch(email);
    }
}
