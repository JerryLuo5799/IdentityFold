using FreeSql;
using IdentityFold.Infrastructure;
using IdentityFold.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.MySql;

namespace IdentityFold.Integration.Tests;

public class OpenApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MySqlContainer _mysql;

    public OpenApiFactory()
    {
        _mysql = new MySqlBuilder("mysql:8.0")
            .WithDatabase("identityfold_test")
            .WithUsername("root")
            .WithPassword("test")
            .Build();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] = "Server=localhost;Database=dummy;Uid=root;Pwd=dummy;",
                ["Database:Type"] = "mysql",
                ["Database:AutoSyncStructure"] = "false",
                ["Snowflake:WorkerId"] = "1"
            })
            .Build();

        builder.UseConfiguration(config);

        builder.ConfigureTestServices(services =>
        {
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
            })
            .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                TestAuthHandler.SchemeName, _ => { });

            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IFreeSql));
            if (descriptor != null) services.Remove(descriptor);

            var connStr = $"Server={_mysql.Hostname};Port={_mysql.GetMappedPublicPort(3306)};Database=identityfold_test;Uid=root;Pwd=test;";
            var freeSql = FreeSqlFactory.Create("mysql", connStr, autoSyncStructure: true);
            services.AddSingleton(freeSql);
        });
    }

    public async Task InitializeAsync() => await _mysql.StartAsync();
    public new async Task DisposeAsync() => await _mysql.DisposeAsync();
}
