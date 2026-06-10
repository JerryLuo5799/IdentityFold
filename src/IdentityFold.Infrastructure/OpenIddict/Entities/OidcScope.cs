using FreeSql.DataAnnotations;

namespace IdentityFold.Infrastructure.OpenIddict.Entities;

[Table(Name = "oidc_scopes")]
public class OidcScope
{
    [Column(IsPrimary = true, IsIdentity = false)]
    public long Id { get; set; }
    public string? Description { get; set; }
    public string? Descriptions { get; set; }
    public string? DisplayName { get; set; }
    public string? DisplayNames { get; set; }
    public string? Name { get; set; }
    public string? Properties { get; set; }
    public string? Resources { get; set; }
}
