using FreeSql;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Infrastructure.Persistence.Configurations;

public static class UserConfiguration
{
    public static void Configure(IFreeSql freeSql)
    {
        freeSql.CodeFirst.ConfigEntity<User>(entity =>
        {
            entity.Name("users");

            entity.Property(u => u.Id)
                .Name("id")
                .IsPrimary(true);

            entity.Property(u => u.Username)
                .Name("username")
                .StringLength(50)
                .IsNullable(false);

            entity.Property(u => u.Email)
                .Name("email")
                .StringLength(100)
                .IsNullable(false);

            entity.Index("uk_users_username", "username", true);
            entity.Index("uk_users_email", "email", true);

            entity.Property(u => u.Phone)
                .Name("phone")
                .StringLength(20);

            entity.Property(u => u.PasswordHash)
                .Name("password_hash")
                .StringLength(256);

            entity.Property(u => u.Status)
                .Name("status");

            entity.Property(u => u.CreatedAt)
                .Name("created_at");

            entity.Property(u => u.UpdatedAt)
                .Name("updated_at");
        });
    }
}
