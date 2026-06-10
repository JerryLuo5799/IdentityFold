using FreeSql.DataAnnotations;
using IdentityFold.Core.Enums;

namespace IdentityFold.Core.Entities;

[Table(Name = "login_logs")]
public class LoginLog : BaseEntity
{
    public long? UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public long? ApplicationId { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
    public LoginStatus Status { get; set; }
    public string? FailureReason { get; set; }
}
