using FreeSql.DataAnnotations;
using IdentityFold.Core.Enums;

namespace IdentityFold.Core.Entities;

[Table(Name = "users")]
public class User : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string? EmployeeId { get; set; }
    public long? DepartmentId { get; set; }
    public UserStatus Status { get; set; } = UserStatus.Active;
    public int FailedLoginCount { get; set; }
    public DateTime? LockoutUntil { get; set; }
    public bool MfaEnabled { get; set; }
    public string? MfaSecret { get; set; }
    public DateTime UpdatedAt { get; set; }
}
