using IdentityFold.Core.Entities;
using IdentityFold.Core.Enums;
using IdentityFold.Core.Interfaces.Repositories;
using IdentityFold.Core.Interfaces.Services;
using IdentityFold.Infrastructure;
using IdentityFold.Infrastructure.OpenIddict.Entities;
using IdentityFold.Infrastructure.OpenIddict.Stores;
using IdentityFold.Web.Gateway;
using IdentityFold.Web.RateLimit;
using IdentityFold.Web.Session;
using IdentityFold.Web.Verification;
using Microsoft.AspNetCore.Authentication.Cookies;
using StackExchange.Redis;
using Yarp.ReverseProxy.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddAntDesign();
builder.Services.AddInfrastructure(builder.Configuration);

var authBuilder = builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath  = "/login";
        options.LogoutPath = "/logout";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

var googleClientId = builder.Configuration["OAuth:Google:ClientId"];
var googleClientSecret = builder.Configuration["OAuth:Google:ClientSecret"];
if (!string.IsNullOrEmpty(googleClientId) && !string.IsNullOrEmpty(googleClientSecret))
{
    authBuilder.AddGoogle(options =>
    {
        options.ClientId = googleClientId;
        options.ClientSecret = googleClientSecret;
        options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    });
}

var githubClientId = builder.Configuration["OAuth:GitHub:ClientId"];
var githubClientSecret = builder.Configuration["OAuth:GitHub:ClientSecret"];
if (!string.IsNullOrEmpty(githubClientId) && !string.IsNullOrEmpty(githubClientSecret))
{
    authBuilder.AddGitHub(options =>
    {
        options.ClientId = githubClientId;
        options.ClientSecret = githubClientSecret;
        options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    });
}

builder.Services.AddAuthorization();

builder.Services.AddOpenIddict()
    .AddCore(options =>
    {
        options.SetDefaultApplicationEntity<OidcApplication>()
               .SetDefaultAuthorizationEntity<OidcAuthorization>()
               .SetDefaultScopeEntity<OidcScope>()
               .SetDefaultTokenEntity<OidcToken>()
               .ReplaceApplicationStore<OidcApplication, FreeSqlApplicationStore>()
               .ReplaceAuthorizationStore<OidcAuthorization, FreeSqlAuthorizationStore>()
               .ReplaceScopeStore<OidcScope, FreeSqlScopeStore>()
               .ReplaceTokenStore<OidcToken, FreeSqlTokenStore>();
    })
    .AddServer(options =>
    {
        options.SetAuthorizationEndpointUris("/connect/authorize")
               .SetTokenEndpointUris("/connect/token")
               .SetUserInfoEndpointUris("/connect/userinfo")
               .SetEndSessionEndpointUris("/connect/logout");

        options.AllowAuthorizationCodeFlow()
               .AllowClientCredentialsFlow()
               .AllowRefreshTokenFlow();

        options.AddDevelopmentEncryptionCertificate()
               .AddDevelopmentSigningCertificate();

        options.UseAspNetCore()
               .EnableAuthorizationEndpointPassthrough()
               .EnableTokenEndpointPassthrough()
               .EnableUserInfoEndpointPassthrough()
               .EnableEndSessionEndpointPassthrough();
    })
    .AddValidation(options =>
    {
        options.UseLocalServer();
        options.UseAspNetCore();
    });

builder.Services.AddSingleton<DatabaseProxyConfigProvider>();
builder.Services.AddSingleton<IProxyConfigProvider>(sp => sp.GetRequiredService<DatabaseProxyConfigProvider>());
builder.Services.AddReverseProxy();

var redisConnStr = builder.Configuration.GetConnectionString("Redis")
    ?? builder.Configuration["Redis:ConnectionString"]
    ?? "localhost:6379";

builder.Services.AddSingleton<IConnectionMultiplexer>(
    ConnectionMultiplexer.Connect(redisConnStr));

builder.Services.AddSingleton<ISessionStore, RedisSessionStore>();
builder.Services.AddSingleton<IRateLimiter, RedisRateLimiter>();
builder.Services.AddSingleton<IVerificationCodeStore, RedisVerificationCodeStore>();

var app = builder.Build();

// Initialize default admin and gateway config
using (var scope = app.Services.CreateScope())
{
    var userRepo    = scope.ServiceProvider.GetRequiredService<IUserRepository>();
    var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
    if (await userRepo.FindByUsernameAsync("admin") is null)
    {
        await userRepo.CreateAsync(new User
        {
            Username     = "admin",
            Email        = "admin@identityfold.local",
            PasswordHash = authService.HashPassword("Admin@123456"),
            Status       = UserStatus.Active
        });
    }

    var proxyConfig = scope.ServiceProvider.GetRequiredService<DatabaseProxyConfigProvider>();
    await proxyConfig.ReloadAsync();
}

if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Error"); app.UseHsts(); }
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<SessionValidationMiddleware>();
app.UseMiddleware<GatewayUserContextMiddleware>();
app.MapReverseProxy();
app.MapRazorPages();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");
app.Run();
