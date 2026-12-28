namespace Fortune.Domain.Divination.Tarot;

/// <summary>
/// The standard 78-card deck, in Waite's order: Major Arcana 0 to 21,
/// then each suit from Ace to King.
/// </summary>
public static class TarotDeck
{
    /// <summary>All 78 cards.</summary>
    public static IReadOnlyList<TarotCard> All { get; } = BuildAll();

    /// <summary>
    /// The 22 Major Arcana only. Draws use this smaller deck until the Minor Arcana readings are written.
    /// </summary>
    public static IReadOnlyList<TarotCard> MajorArcana { get; } = [.. All.Where(card => card.Arcana == Arcana.Major)];

    private static TarotCard[] BuildAll()
    {
        var majors = Enum.GetValues<MajorArcanum>().Select(TarotCard.OfMajor);
        var minors =
            from suit in Enum.GetValues<Suit>()
            from rank in Enum.GetValues<MinorRank>()
            select TarotCard.OfMinor(suit, rank);

        return [.. majors, .. minors];
    }
}
