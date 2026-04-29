using FreeSql;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Infrastructure.Persistence.Configurations;

public static class OidcClientConfiguration
{
    public static void Configure(IFreeSql freeSql)
    {
        freeSql.CodeFirst.ConfigEntity<OidcClient>(entity =>
        {
            entity.Name("oidc_clients");

            entity.Property(a => a.Id)
                .Name("id")
                .IsPrimary(true);

            entity.Property(a => a.Name)
                .Name("name")
                .StringLength(100)
                .IsNullable(false);

            entity.Property(a => a.ClientId)
                .Name("client_id")
                .StringLength(100)
                .IsNullable(false);

            entity.Index("uk_oidc_clients_client_id", "client_id", true);

            entity.Property(a => a.ClientSecret)
                .Name("client_secret")
                .StringLength(256)
                .IsNullable(false);

            entity.Property(a => a.Description)
                .Name("description")
                .StringLength(500);

            entity.Property(a => a.Icon)
                .Name("icon")
                .StringLength(500);

            entity.Property(a => a.Status)
                .Name("status");

            entity.Property(a => a.RedirectUris)
                .Name("redirect_uris");

            entity.Property(a => a.AccessTokenLifetime)
                .Name("access_token_lifetime");

            entity.Property(a => a.RefreshTokenLifetime)
                .Name("refresh_token_lifetime");

            entity.Property(a => a.CreatedAt)
                .Name("created_at");

            entity.Property(a => a.UpdatedAt)
                .Name("updated_at");
        });
    }
}
