using FreeSql.DataAnnotations;

namespace IdentityFold.Core.Entities;

[Table(Name = "departments")]
public class Department : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public long? ParentId { get; set; }
    public string Path { get; set; } = string.Empty;
    public int Level { get; set; }
    public long? LeaderId { get; set; }
    public int OrderIndex { get; set; }
}
