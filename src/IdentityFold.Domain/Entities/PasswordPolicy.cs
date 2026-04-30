namespace IdentityFold.Domain.Entities;

public class PasswordPolicy
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public int MinLength { get; private set; } = 8;
    public bool RequireUppercase { get; private set; } = true;
    public bool RequireLowercase { get; private set; } = true;
    public bool RequireDigit { get; private set; } = true;
    public bool RequireSpecialChar { get; private set; } = true;
    public int? MaxAgeDays { get; private set; }
    public int? HistoryCount { get; private set; }
    public int? MaxFailedAttempts { get; private set; }
    public int? LockoutDurationMinutes { get; private set; }
    public bool IsDefault { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private PasswordPolicy() { }

    public static PasswordPolicy Create(
        string name,
        int minLength = 8,
        bool requireUppercase = true,
        bool requireLowercase = true,
        bool requireDigit = true,
        bool requireSpecialChar = true,
        int? maxAgeDays = null,
        int? historyCount = null,
        int? maxFailedAttempts = null,
        int? lockoutDurationMinutes = null,
        bool isDefault = false)
    {
        return new PasswordPolicy
        {
            Id = Guid.NewGuid(),
            Name = name,
            MinLength = minLength,
            RequireUppercase = requireUppercase,
            RequireLowercase = requireLowercase,
            RequireDigit = requireDigit,
            RequireSpecialChar = requireSpecialChar,
            MaxAgeDays = maxAgeDays,
            HistoryCount = historyCount,
            MaxFailedAttempts = maxFailedAttempts,
            LockoutDurationMinutes = lockoutDurationMinutes,
            IsDefault = isDefault,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(
        string name,
        int minLength,
        bool requireUppercase,
        bool requireLowercase,
        bool requireDigit,
        bool requireSpecialChar,
        int? maxAgeDays,
        int? historyCount,
        int? maxFailedAttempts,
        int? lockoutDurationMinutes)
    {
        Name = name;
        MinLength = minLength;
        RequireUppercase = requireUppercase;
        RequireLowercase = requireLowercase;
        RequireDigit = requireDigit;
        RequireSpecialChar = requireSpecialChar;
        MaxAgeDays = maxAgeDays;
        HistoryCount = historyCount;
        MaxFailedAttempts = maxFailedAttempts;
        LockoutDurationMinutes = lockoutDurationMinutes;
        UpdatedAt = DateTime.UtcNow;
    }
}
