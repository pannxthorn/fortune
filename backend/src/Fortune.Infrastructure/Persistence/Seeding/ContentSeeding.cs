using Fortune.Infrastructure.Divination.Tarot.Content;
using Microsoft.EntityFrameworkCore;

namespace Fortune.Infrastructure.Persistence.Seeding;

/// <summary>
/// Loads the reading texts from the content files. EF Core runs this after
/// <c>dotnet ef database update</c> and <c>Database.Migrate()</c>, so the content is always in step
/// with the files. Each system that has content adds its seeder here.
/// </summary>
public static class ContentSeeding
{
    public static DbContextOptionsBuilder UseContentSeeding(this DbContextOptionsBuilder options)
    {
        ArgumentNullException.ThrowIfNull(options);

        // The dotnet ef tool calls the synchronous version, the app calls the async one.
        return options.UseSeeding(Seed).UseAsyncSeeding(SeedAsync);
    }

    // EF Core also seeds after migrating down to an older migration, such as
    // "dotnet ef database update CreateModuleSchemas". The content tables may not exist then,
    // so seed only when every migration is applied.
    private static void Seed(DbContext context, bool storeManagementPerformed)
    {
        if (context.Database.GetPendingMigrations().Any())
        {
            return;
        }

        TarotMeaningSeeder.Seed(context);
    }

    private static async Task SeedAsync(DbContext context, bool storeManagementPerformed, CancellationToken cancellationToken)
    {
        var pending = await context.Database.GetPendingMigrationsAsync(cancellationToken);
        if (pending.Any())
        {
            return;
        }

        await TarotMeaningSeeder.SeedAsync(context, cancellationToken);
    }
}
