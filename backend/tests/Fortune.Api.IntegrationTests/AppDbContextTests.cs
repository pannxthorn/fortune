using Fortune.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Fortune.Api.IntegrationTests;

public sealed class AppDbContextTests(FortuneApiFactory factory)
{
    [Fact]
    public async Task Migrate_AppliesEveryMigration()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<AppDbContext>().Database;

        var applied = await database.GetAppliedMigrationsAsync(TestContext.Current.CancellationToken);
        var pending = await database.GetPendingMigrationsAsync(TestContext.Current.CancellationToken);

        applied.ShouldContain(migration => migration.EndsWith("_CreateModuleSchemas", StringComparison.Ordinal));
        applied.ShouldContain(migration => migration.EndsWith("_AddTarotCardMeanings", StringComparison.Ordinal));
        pending.ShouldBeEmpty();
    }

    [Fact]
    public async Task Model_HasNoChangesMissingFromMigrations()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<AppDbContext>().Database;

        var hasChanges = database.HasPendingModelChanges();

        hasChanges.ShouldBeFalse("run 'dotnet ef migrations add' to add a migration for the model changes");
    }

    [Fact]
    public async Task SqlQuery_ThroughEfCore_ReadsFromPostgres()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<AppDbContext>().Database;

        var name = await database
            .SqlQueryRaw<string>("SELECT current_database() AS \"Value\"")
            .SingleAsync(TestContext.Current.CancellationToken);

        name.ShouldBe(factory.DatabaseName);
    }
}
