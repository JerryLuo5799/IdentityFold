using FreeSql.DataAnnotations;

namespace IdentityFold.Core.Entities;

[Table(Name = "gateway_destinations")]
public class GatewayDestination : BaseEntity
{
    public long RouteId { get; set; }
    public string DestinationId { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public bool Enabled { get; set; } = true;
}
