using FreeSql.DataAnnotations;

namespace IdentityFold.Infrastructure.OpenIddict.Entities;

[Table(Name = "oidc_tokens")]
public class OidcToken
{
    [Column(IsPrimary = true, IsIdentity = false)]
    public long Id { get; set; }
    public long? ApplicationId { get; set; }
    public long? AuthorizationId { get; set; }
    public DateTime? CreationDate { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public string? Payload { get; set; }
    public DateTime? RedemptionDate { get; set; }
    public string? ReferenceId { get; set; }
    public string? Status { get; set; }
    public string? Subject { get; set; }
    public string? Type { get; set; }
    public string? Properties { get; set; }
}
