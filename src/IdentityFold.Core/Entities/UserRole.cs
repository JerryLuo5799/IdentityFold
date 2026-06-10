using FreeSql.DataAnnotations;

namespace IdentityFold.Core.Entities;

[Table(Name = "user_roles")]
public class UserRole : BaseEntity
{
    public long UserId { get; set; }
    public long RoleId { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public string? Conditions { get; set; }
}
