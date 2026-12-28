using Fortune.Domain.Divination.Tarot;
using Fortune.Infrastructure.Divination.Tarot.Content;
using Fortune.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Fortune.Api.IntegrationTests.Divination.Tarot;

/// <summary>
/// The factory has already run the migrations, which seed the content once.
/// </summary>
public sealed class TarotMeaningSeederTests(FortuneApiFactory factory)
{
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    [Fact]
    public async Task SeedAsync_RunTwice_LeavesOneRowPerCardAndOrientation()
    {
        await SeedAsync();
        await SeedAsync();

        var rows = await ReadRowsAsync();
        rows.Count.ShouldBe(TarotContent.Load().Count);
        rows.Select(row => (row.CardCode, row.IsReversed)).Distinct().Count().ShouldBe(rows.Count);
    }

    [Fact]
    public async Task SeedAsync_ChangedOrExtraRows_AreMadeToMatchTheContentFiles()
    {
        var expected = TarotContent.Load().Single(entry => string.Equals(entry.CardCode, "the_fool", StringComparison.Ordinal) && !entry.IsReversed);
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var fool = await context.TarotCardMeanings.SingleAsync(row => row.CardCode == "the_fool" && !row.IsReversed, CancellationToken);
            fool.ChangeContent("แก้ไข", "Edited", "Nowhere");
            context.TarotCardMeanings.Add(new TarotCardMeaning("ace_of_wands", isReversed: false, "ทดสอบ", "Test", "Nowhere"));
            await context.SaveChangesAsync(CancellationToken);
        }

        await SeedAsync();

        var rows = await ReadRowsAsync();
        rows.ShouldNotContain(row => row.CardCode == "ace_of_wands");
        var restored = rows.Single(row => string.Equals(row.CardCode, "the_fool", StringComparison.Ordinal) && !row.IsReversed);
        (restored.TextTh, restored.TextEn, restored.Source).ShouldBe((expected.TextTh, expected.TextEn, expected.Source));
    }

    [Fact]
    public async Task SaveChanges_SecondRowForTheSameCardAndOrientation_IsRejected()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        context.TarotCardMeanings.Add(new TarotCardMeaning("the_fool", isReversed: false, "ซ้ำ", "Duplicate", "Nowhere"));

        await Should.ThrowAsync<DbUpdateException>(() => context.SaveChangesAsync(CancellationToken));
    }

    private async Task SeedAsync()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        await TarotMeaningSeeder.SeedAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>(), CancellationToken);
    }

    private async Task<List<TarotCardMeaning>> ReadRowsAsync()
    {
        await using var scope = factory.Services.CreateAsyncScope();

        return await scope.ServiceProvider.GetRequiredService<AppDbContext>()
            .TarotCardMeanings.AsNoTracking().ToListAsync(CancellationToken);
    }
}
