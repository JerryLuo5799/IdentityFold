using DotNet.Testcontainers.Builders;
using FreeSql;
using Testcontainers.PostgreSql;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityFold.IntegrationTests;

public class TestFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres;
    private WebApplicationFactory<Program> _factory = null!;
    private IFreeSql _freeSql = null!;

    public TestFixture()
    {
        _postgres = new PostgreSqlBuilder("postgres:16-alpine")
            .WithDatabase("identityfold_test")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .WithPortBinding(5432, true)
            .Build();
    }

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                builder.ConfigureServices(services =>
                {
                    services.AddSingleton<IFreeSql>(sp =>
                    {
                        return new FreeSqlBuilder()
                            .UseConnectionString(FreeSql.DataType.PostgreSQL, _postgres.GetConnectionString())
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
        await _postgres.DisposeAsync();
    }

    public HttpClient CreateClient() => _factory.CreateClient();
    public IFreeSql GetFreeSql() => _freeSql;
}
