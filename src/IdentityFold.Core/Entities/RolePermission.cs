using FreeSql.DataAnnotations;

namespace IdentityFold.Core.Entities;

[Table(Name = "role_permissions")]
public class RolePermission
{
    [Column(IsPrimary = true)]
    public long RoleId { get; set; }
    [Column(IsPrimary = true)]
    public long PermissionId { get; set; }
    public long? CreatedBy { get; set; }
    public string? CreatedByName { get; set; }
    public DateTime CreatedAt { get; set; }
}
