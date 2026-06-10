using FreeSql.DataAnnotations;

namespace IdentityFold.Core.Entities;

[Table(Name = "gateway_routes")]
public class GatewayRoute : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string RouteId { get; set; } = string.Empty;
    public string MatchPath { get; set; } = string.Empty;
    public string? MatchMethods { get; set; }
    public string? TransformPathPrefix { get; set; }
    public int Order { get; set; }
    public bool Enabled { get; set; } = true;
}
