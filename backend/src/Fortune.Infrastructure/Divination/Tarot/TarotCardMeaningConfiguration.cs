using Fortune.Domain.Divination.Tarot;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fortune.Infrastructure.Divination.Tarot;

public sealed class TarotCardMeaningConfiguration : IEntityTypeConfiguration<TarotCardMeaning>
{
    private const int MaxCardCodeLength = 40;

    public void Configure(EntityTypeBuilder<TarotCardMeaning> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(meaning => meaning.Id);
        builder.Property(meaning => meaning.Id).ValueGeneratedNever();
        builder.Property(meaning => meaning.CardCode).HasMaxLength(MaxCardCodeLength);
        builder.HasIndex(meaning => new { meaning.CardCode, meaning.IsReversed }).IsUnique();
    }
}
