using FreeSql;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Infrastructure.Persistence.Configurations;

public static class DepartmentConfiguration
{
    public static void Configure(IFreeSql freeSql)
    {
        freeSql.CodeFirst.ConfigEntity<Department>(entity =>
        {
            entity.Name("departments");

            entity.Property(d => d.Id)
                .Name("id")
                .IsPrimary(true);

            entity.Property(d => d.Name)
                .Name("name")
                .StringLength(100)
                .IsNullable(false);

            entity.Property(d => d.Code)
                .Name("code")
                .StringLength(100)
                .IsNullable(false);

            entity.Property(d => d.ParentId)
                .Name("parent_id");

            entity.Property(d => d.ManagerId)
                .Name("manager_id")
                .StringLength(50);

            entity.Property(d => d.CreatedAt)
                .Name("created_at");

            entity.Property(d => d.UpdatedAt)
                .Name("updated_at");
        });
    }
}
