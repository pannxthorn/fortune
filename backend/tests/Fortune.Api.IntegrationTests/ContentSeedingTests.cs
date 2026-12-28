using Fortune.Infrastructure.Persistence;
using Fortune.Infrastructure.Persistence.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Fortune.Api.IntegrationTests;

/// <summary>
/// Each test migrates its own empty database, so rolling back never touches the shared one.
/// </summary>
public sealed class ContentSeedingTests(FortuneApiFactory factory)
{
    private const string FirstMigration = "CreateModuleSchemas";

    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    [Fact]
    public void Migrate_DownToMigrationBeforeTheContentTables_SkipsSeeding()
    {
        using var context = CreateContext("seeding_sync");
        var migrator = context.GetService<IMigrator>();
        migrator.Migrate();
        context.TarotCardMeanings.Count().ShouldBe(44);

        Should.NotThrow(() => migrator.Migrate(FirstMigration));

        context.Database.GetAppliedMigrations().ShouldHaveSingleItem().ShouldEndWith(FirstMigration);
    }

    [Fact]
    public async Task MigrateAsync_DownToMigrationBeforeTheContentTables_SkipsSeeding()
    {
        await using var context = CreateContext("seeding_async");
        var migrator = context.GetService<IMigrator>();
        await migrator.MigrateAsync(cancellationToken: CancellationToken);
        (await context.TarotCardMeanings.CountAsync(CancellationToken)).ShouldBe(44);

        await Should.NotThrowAsync(() => migrator.MigrateAsync(FirstMigration, CancellationToken));

        var applied = await context.Database.GetAppliedMigrationsAsync(CancellationToken);
        applied.ShouldHaveSingleItem().ShouldEndWith(FirstMigration);
    }

    private AppDbContext CreateContext(string database)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(factory.ConnectionStringFor(database))
            .UseSnakeCaseNamingConvention();
        options.UseContentSeeding();

        return new AppDbContext(options.Options);
    }
}
