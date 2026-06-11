using FreeSql;
using IdentityFold.Core.Interfaces.Repositories;
using IdentityFold.Core.Interfaces.Services;
using IdentityFold.Core.Services;
using IdentityFold.Infrastructure.Email;
using IdentityFold.Infrastructure.License;
using IdentityFold.Infrastructure.OpenIddict.Entities;
using IdentityFold.Infrastructure.OpenIddict.Stores;
using IdentityFold.Infrastructure.Persistence;
using IdentityFold.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityFold.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var dbType  = configuration["Database:Type"] ?? "mysql";
        var connStr = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' is missing.");

        if (!ushort.TryParse(configuration["Snowflake:WorkerId"] ?? "1", out var workerId))
            throw new InvalidOperationException("Configuration 'Snowflake:WorkerId' must be a valid number between 0 and 65535.");
        SnowflakeIdGenerator.Initialize(workerId);

        var autoSync = configuration.GetValue<bool>("Database:AutoSyncStructure");
        var freeSql = FreeSqlFactory.Create(dbType, connStr, autoSync);
        services.AddSingleton(freeSql);

        // Repositories
        services.AddScoped<IUserRepository,              UserRepository>();
        services.AddScoped<IDepartmentRepository,        DepartmentRepository>();
        services.AddScoped<ILoginLogRepository,          LoginLogRepository>();
        services.AddScoped<IRoleRepository,              RoleRepository>();
        services.AddScoped<IPermissionRepository,        PermissionRepository>();
        services.AddScoped<IApplicationRepository,       ApplicationRepository>();
        services.AddScoped<IUserRoleRepository,          UserRoleRepository>();
        services.AddScoped<IUserPermissionRepository,    UserPermissionRepository>();
        services.AddScoped<IGatewayRouteRepository,      GatewayRouteRepository>();
        services.AddScoped<IGatewayDestinationRepository, GatewayDestinationRepository>();
        services.AddScoped<IUserExternalLoginRepository,  UserExternalLoginRepository>();

        // OpenIddict stores (registered as scoped for DI compatibility)
        services.AddScoped<FreeSqlApplicationStore>();
        services.AddScoped<FreeSqlAuthorizationStore>();
        services.AddScoped<FreeSqlScopeStore>();
        services.AddScoped<FreeSqlTokenStore>();

        // License
        services.AddSingleton<ILicenseService, CommunityLicenseService>();

        // Auth
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IMfaService, MfaService>();
        services.AddSingleton<IPasswordPolicy, PasswordPolicy>();

        // Email
        services.AddScoped<IEmailService, SmtpEmailService>();

        return services;
    }
}
