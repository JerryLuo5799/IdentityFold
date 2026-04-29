using FreeSql;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Infrastructure.Persistence.Configurations;

public static class RoleConfiguration
{
    public static void Configure(IFreeSql freeSql)
    {
        freeSql.CodeFirst.ConfigEntity<Role>(entity =>
        {
            entity.Name("roles");

            entity.Property(r => r.Id)
                .Name("id")
                .IsPrimary(true);

            entity.Property(r => r.Name)
                .Name("name")
                .StringLength(50)
                .IsNullable(false);

            entity.Property(r => r.Code)
                .Name("code")
                .StringLength(50)
                .IsNullable(false);

            entity.Index("uk_roles_code", "code", true);

            entity.Property(r => r.Description)
                .Name("description")
                .StringLength(200);

            entity.Property(r => r.IsGlobal)
                .Name("is_global");

            entity.Property(r => r.ApplicationId)
                .Name("application_id");

            entity.Property(r => r.CreatedAt)
                .Name("created_at");

            entity.Property(r => r.UpdatedAt)
                .Name("updated_at");
        });
    }
}
