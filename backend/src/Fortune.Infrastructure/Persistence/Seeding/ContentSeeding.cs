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
        return options
            .UseSeeding((context, _) => TarotMeaningSeeder.Seed(context))
            .UseAsyncSeeding((context, _, cancellationToken) => TarotMeaningSeeder.SeedAsync(context, cancellationToken));
    }
}
