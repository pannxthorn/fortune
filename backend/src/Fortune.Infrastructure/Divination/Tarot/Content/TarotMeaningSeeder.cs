using Fortune.Domain.Divination.Tarot;
using Microsoft.EntityFrameworkCore;

namespace Fortune.Infrastructure.Divination.Tarot.Content;

/// <summary>
/// Makes the tarot_card_meanings table match the content files: adds missing rows, updates changed
/// texts and removes rows that are no longer in the files. Running it again changes nothing.
/// </summary>
public static class TarotMeaningSeeder
{
    public static void Seed(DbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var meanings = context.Set<TarotCardMeaning>();
        Apply(TarotContent.Load(), meanings, [.. meanings]);
        context.SaveChanges();
    }

    public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);

        var meanings = context.Set<TarotCardMeaning>();
        Apply(TarotContent.Load(), meanings, await meanings.ToListAsync(cancellationToken));
        await context.SaveChangesAsync(cancellationToken);
    }

    private static void Apply(IReadOnlyList<TarotMeaningEntry> entries, DbSet<TarotCardMeaning> meanings, List<TarotCardMeaning> stored)
    {
        var storedByKey = stored.ToDictionary(meaning => (meaning.CardCode, meaning.IsReversed));
        foreach (var entry in entries)
        {
            if (storedByKey.Remove((entry.CardCode, entry.IsReversed), out var meaning))
            {
                meaning.ChangeContent(entry.TextTh, entry.TextEn, entry.Source);
            }
            else
            {
                meanings.Add(new TarotCardMeaning(entry.CardCode, entry.IsReversed, entry.TextTh, entry.TextEn, entry.Source));
            }
        }

        meanings.RemoveRange(storedByKey.Values);
    }
}
