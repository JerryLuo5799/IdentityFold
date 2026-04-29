using FreeSql;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Infrastructure.Persistence.Configurations;

public static class PermissionConfiguration
{
    public static void Configure(IFreeSql freeSql)
    {
        freeSql.CodeFirst.ConfigEntity<Permission>(entity =>
        {
            entity.Name("permissions");

            entity.Property(p => p.Id)
                .Name("id")
                .IsPrimary(true);

            entity.Property(p => p.Name)
                .Name("name")
                .StringLength(100)
                .IsNullable(false);

            entity.Property(p => p.Code)
                .Name("code")
                .StringLength(100)
                .IsNullable(false);

            entity.Property(p => p.Description)
                .Name("description")
                .StringLength(500);

            entity.Property(p => p.ApplicationId)
                .Name("application_id");
        });
    }
}
