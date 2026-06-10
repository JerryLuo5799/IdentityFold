using FreeSql.DataAnnotations;

namespace IdentityFold.Core.Entities;

[Table(Name = "user_permissions")]
public class UserPermission : BaseEntity
{
    public long UserId { get; set; }
    public long PermissionId { get; set; }
    public DateTime? ExpiresAt { get; set; }
}
