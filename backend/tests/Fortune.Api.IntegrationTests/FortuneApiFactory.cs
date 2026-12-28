using Fortune.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Testcontainers.PostgreSql;

[assembly: AssemblyFixture(typeof(Fortune.Api.IntegrationTests.FortuneApiFactory))]

namespace Fortune.Api.IntegrationTests;

/// <summary>
/// Starts one real PostgreSQL container for the whole test run, applies the migrations,
/// and points the API at it. Docker must be running.
/// </summary>
public sealed class FortuneApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    // Keep in step with the image in compose.dev.yaml.
    private const string PostgresImage = "postgres:18-alpine";

    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder(PostgresImage).Build();

    public string DatabaseName => new NpgsqlConnectionStringBuilder(_postgres.GetConnectionString()).Database!;

    /// <summary>A connection string for another database in the same container, for tests that need an empty one.</summary>
    public string ConnectionStringFor(string database) =>
        new NpgsqlConnectionStringBuilder(_postgres.GetConnectionString()) { Database = database }.ConnectionString;

    public async ValueTask InitializeAsync()
    {
        await _postgres.StartAsync();

        await using var scope = Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Fortune", _postgres.GetConnectionString());

        // Every test client shares one rate limit partition, so the normal 60 a minute would make
        // tests fail at random as more are added. Pipeline/RateLimitingTests checks the limit itself.
        builder.UseSetting("RateLimiting:PermitsPerMinute", "100000");
    }
}
