using FreeSql.DataAnnotations;
using IdentityFold.Core.Enums;

namespace IdentityFold.Core.Entities;

[Table(Name = "applications")]
public class Application : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IconUrl { get; set; }
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Active;
    public string OpenIddictApplicationId { get; set; } = string.Empty;
}
