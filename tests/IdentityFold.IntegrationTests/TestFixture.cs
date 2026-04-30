using DotNet.Testcontainers.Builders;
using FreeSql;
using Testcontainers.MySql;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityFold.IntegrationTests;

public class TestFixture : IAsyncLifetime
{
    private readonly MySqlContainer _mysql;
    private WebApplicationFactory<Program> _factory = null!;
    private IFreeSql _freeSql = null!;

    public TestFixture()
    {
        _mysql = new MySqlBuilder("mysql:8.0")
            .WithDatabase("identityfold_test")
            .WithUsername("root")
            .WithPassword("1@yicall.com")
            .WithPortBinding(3306, true)
            .WithEnvironment("MYSQL_ROOT_PASSWORD", "1@yicall.com")
            .Build();
    }

    public async Task InitializeAsync()
    {
        await _mysql.StartAsync();

        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                builder.ConfigureServices(services =>
                {
                    services.AddSingleton<IFreeSql>(sp =>
                    {
                        return new FreeSqlBuilder()
                            .UseConnectionString(FreeSql.DataType.MySql, _mysql.GetConnectionString())
                            .UseAutoSyncStructure(true)
                            .Build();
                    });
                    services.AddSingleton<IUserRepository, InMemoryUserRepository>();
                });
            });

        _freeSql = _factory.Services.GetRequiredService<IFreeSql>();
    }

    public async Task DisposeAsync()
    {
        await _factory.DisposeAsync();
        await _mysql.DisposeAsync();
    }

    public HttpClient CreateClient() => _factory.CreateClient();
    public IFreeSql GetFreeSql() => _freeSql;
}
