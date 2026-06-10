using FreeSql.DataAnnotations;

namespace IdentityFold.Core.Entities;

public abstract class BaseEntity
{
    [Column(IsPrimary = true, IsIdentity = false)]
    public long Id { get; set; }
    public long? CreatedBy { get; set; }
    public string? CreatedByName { get; set; }
    public DateTime CreatedAt { get; set; }
}
