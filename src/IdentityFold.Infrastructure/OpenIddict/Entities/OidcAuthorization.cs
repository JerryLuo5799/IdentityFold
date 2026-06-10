using FreeSql.DataAnnotations;

namespace IdentityFold.Infrastructure.OpenIddict.Entities;

[Table(Name = "oidc_authorizations")]
public class OidcAuthorization
{
    [Column(IsPrimary = true, IsIdentity = false)]
    public long Id { get; set; }
    public long? ApplicationId { get; set; }
    public DateTime? CreationDate { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public string? Scopes { get; set; }
    public string? Status { get; set; }
    public string? Subject { get; set; }
    public string? Type { get; set; }
    public string? Properties { get; set; }
}
