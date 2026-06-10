using FreeSql.DataAnnotations;

namespace IdentityFold.Core.Entities;

[Table(Name = "roles")]
public class Role : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public long? ApplicationId { get; set; }
    public long? ParentRoleId { get; set; }
}
