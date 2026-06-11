using FreeSql.DataAnnotations;

namespace IdentityFold.Core.Entities;

[Table(Name = "user_external_logins")]
public class UserExternalLogin : BaseEntity
{
    public long UserId { get; set; }
    public string Provider { get; set; } = string.Empty;
    public string ProviderUserId { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
}
