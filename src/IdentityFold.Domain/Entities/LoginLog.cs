namespace IdentityFold.Domain.Entities;

public class LoginLog
{
    public Guid Id { get; private set; }
    public Guid? UserId { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string IpAddress { get; private set; } = string.Empty;
    public string? UserAgent { get; private set; }
    public bool IsSuccess { get; private set; }
    public string? FailureReason { get; private set; }
    public DateTime LoginTime { get; private set; }

    private LoginLog() { }

    public static LoginLog CreateSuccess(Guid userId, string email, string ipAddress, string? userAgent)
    {
        return new LoginLog
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Email = email,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            IsSuccess = true,
            LoginTime = DateTime.UtcNow
        };
    }

    public static LoginLog CreateFailure(string email, string ipAddress, string? userAgent, string failureReason)
    {
        return new LoginLog
        {
            Id = Guid.NewGuid(),
            Email = email,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            IsSuccess = false,
            FailureReason = failureReason,
            LoginTime = DateTime.UtcNow
        };
    }
}
