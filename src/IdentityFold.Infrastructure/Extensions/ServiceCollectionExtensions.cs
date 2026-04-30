using FreeSql;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Interfaces;
using IdentityFold.Infrastructure.Caching;
using IdentityFold.Infrastructure.ExternalServices;
using IdentityFold.Infrastructure.Identity;
using IdentityFold.Infrastructure.Messaging;
using IdentityFold.Infrastructure.Persistence;
using IdentityFold.Infrastructure.Persistence.Repositories;
using IdentityFold.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityFold.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Database
        var dbConfig = configuration.GetSection("Database").Get<DatabaseConfig>();
        var autoSyncStructure = configuration.GetValue<bool>("Database:AutoSyncStructure", false);
        var freeSql = new FreeSqlBuilder()
            .UseConnectionString(dbConfig!.Type, dbConfig.ConnectionString)
            .UseAutoSyncStructure(autoSyncStructure)
            .Build();

        services.AddSingleton(freeSql);
        services.AddScoped<AppDbContext>();

        // Caching
        var cacheProvider = configuration.GetValue<string>("Infrastructure:Cache:Provider");
        services.AddCaching(cacheProvider, configuration);

        // Messaging
        var messageQueueProvider = configuration.GetValue<string>("Infrastructure:MessageQueue:Provider");
        services.AddMessaging(messageQueueProvider, configuration);

        // Services
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<ILicenseService, LicenseService>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IOidcClientRepository, OidcClientRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IUserMfaRepository, UserMfaRepository>();
        services.AddScoped<ILoginLogRepository, LoginLogRepository>();
        services.AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>();
        services.AddScoped<IUserRoleRepository, UserRoleRepository>();
        services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        
        // Phase 2 Repositories
        services.AddScoped<ISamlConfigurationRepository, SamlConfigurationRepository>();
        services.AddScoped<ICasConfigurationRepository, CasConfigurationRepository>();
        services.AddScoped<ILdapConfigurationRepository, LdapConfigurationRepository>();
        services.AddScoped<IWebAuthnCredentialRepository, WebAuthnCredentialRepository>();
        services.AddScoped<IPasswordPolicyRepository, PasswordPolicyRepository>();
        services.AddScoped<ICustomFieldRepository, CustomFieldRepository>();
        services.AddScoped<IUserCustomFieldValueRepository, UserCustomFieldValueRepository>();
        services.AddScoped<ITagRepository, TagRepository>();
        services.AddScoped<IUserTagRepository, UserTagRepository>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<IWebhookConfigurationRepository, WebhookConfigurationRepository>();
        services.AddScoped<IWebhookLogRepository, WebhookLogRepository>();
        services.AddScoped<ILicenseRepository, LicenseRepository>();
        
        // Phase 3 Repositories
        services.AddScoped<IUserLifecycleRepository, UserLifecycleRepository>();
        services.AddScoped<IApprovalWorkflowRepository, ApprovalWorkflowRepository>();
        services.AddScoped<IApprovalRequestRepository, ApprovalRequestRepository>();
        services.AddScoped<IApprovalHistoryRepository, ApprovalHistoryRepository>();
        
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<ITotpService, TotpService>();

        // Social Login Providers
        services.AddHttpClient<DingTalkLoginProvider>();
        services.AddHttpClient<WeComLoginProvider>();
        services.AddHttpClient<FeishuLoginProvider>();
        services.AddHttpClient<WeChatLoginProvider>();
        services.AddHttpClient<GitHubLoginProvider>();
        services.AddHttpClient<GoogleLoginProvider>();

        // OpenIddict
        services.AddOpenIddictConfig();

        return services;
    }

    private static void AddCaching(this IServiceCollection services, string? provider, IConfiguration configuration)
    {
        switch (provider?.ToLower())
        {
            case "redis":
                var connectionString = configuration.GetValue<string>("Infrastructure:Cache:ConnectionString");
                services.AddStackExchangeRedisCache(options =>
                {
                    options.Configuration = connectionString;
                });
                services.AddSingleton<ICacheProvider, RedisCacheProvider>();
                break;
            case "inmemory":
                services.AddMemoryCache();
                services.AddSingleton<ICacheProvider, InMemoryCacheProvider>();
                break;
            default:
                services.AddSingleton<ICacheProvider, NoCacheProvider>();
                break;
        }
    }

    private static void AddMessaging(this IServiceCollection services, string? provider, IConfiguration configuration)
    {
        switch (provider?.ToLower())
        {
            case "redisstreams":
                services.AddSingleton<IMessageQueue, RedisStreamsMessageQueue>();
                break;
            default:
                services.AddSingleton<IMessageQueue, InMemoryMessageQueue>();
                break;
        }
    }
}

public class DatabaseConfig
{
    public DataType Type { get; set; }
    public string ConnectionString { get; set; } = string.Empty;
}
