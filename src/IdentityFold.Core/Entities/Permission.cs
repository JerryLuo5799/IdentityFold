using FreeSql.DataAnnotations;

namespace IdentityFold.Core.Entities;

[Table(Name = "permissions")]
public class Permission : BaseEntity
{
    public long ApplicationId { get; set; }
    public string Resource { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? GroupName { get; set; }
}
