using FreeSql;
using FreeSql.Internal;

namespace IdentityFold.Infrastructure.Persistence;

public static class FreeSqlFactory
{
    public static IFreeSql Create(string dbType, string connectionString, bool autoSyncStructure = false)
    {
        var dataType = dbType.ToLowerInvariant() switch
        {
            "mysql"                    => DataType.MySql,
            "postgresql" or "postgres" => DataType.PostgreSQL,
            "dameng"                   => DataType.Dameng,
            "kingbasees"               => DataType.KingbaseES,
            "gaussdb"                  => DataType.PostgreSQL,  // GaussDB is PostgreSQL-compatible
            _ => throw new ArgumentException($"Unsupported DB_TYPE: {dbType}")
        };

        var builder = new FreeSqlBuilder()
            .UseConnectionString(dataType, connectionString)
            .UseNameConvert(NameConvertType.PascalCaseToUnderscoreWithLower);

        if (autoSyncStructure)
            builder.UseAutoSyncStructure(true);

        return builder.Build();
    }
}
