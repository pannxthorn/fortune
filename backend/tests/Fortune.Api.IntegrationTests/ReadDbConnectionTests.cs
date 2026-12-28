using Fortune.Application.Persistence;
using Fortune.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace Fortune.Api.IntegrationTests;

public sealed class ReadDbConnectionTests(FortuneApiFactory factory)
{
    [Fact]
    public async Task QueryAsync_AfterMigration_FindsOneSchemaPerModule()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var reader = scope.ServiceProvider.GetRequiredService<IReadDbConnection>();

        var rows = await reader.QueryAsync<SchemaRow>(
            "SELECT schema_name FROM information_schema.schemata WHERE schema_name = ANY(@Schemas)",
            new { Schemas = ModuleSchemas.All.ToArray() },
            TestContext.Current.CancellationToken);

        rows.Select(row => row.SchemaName).ShouldBe(ModuleSchemas.All, ignoreOrder: true);
    }

    [Fact]
    public async Task QuerySingleOrDefaultAsync_WithParameter_ReturnsValue()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var reader = scope.ServiceProvider.GetRequiredService<IReadDbConnection>();

        var value = await reader.QuerySingleOrDefaultAsync<int>(
            "SELECT @Value",
            new { Value = 42 },
            TestContext.Current.CancellationToken);

        value.ShouldBe(42);
    }

    // Filled by Dapper from the snake_case column schema_name.
    private sealed class SchemaRow
    {
        public string SchemaName { get; init; } = string.Empty;
    }
}
