namespace Fortune.Domain.Divination.Tarot;

public static class TarotSpreadPositions
{
    private static readonly SpreadPosition[] OneCard = [SpreadPosition.Only];

    private static readonly SpreadPosition[] ThreeCards = [SpreadPosition.Past, SpreadPosition.Present, SpreadPosition.Future];

    /// <summary>The positions of a spread, in the order the cards are drawn and shown.</summary>
    public static IReadOnlyList<SpreadPosition> Of(TarotSpread spread) => spread switch
    {
        TarotSpread.OneCard => OneCard,
        TarotSpread.ThreeCards => ThreeCards,
        _ => throw new ArgumentOutOfRangeException(nameof(spread)),
    };
}
