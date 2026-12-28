namespace Fortune.Domain.Divination.Tarot;

/// <summary>
/// Draws cards for a spread. The server passes <see cref="Random.Shared"/>;
/// tests pass a <see cref="Random"/> whose results they control.
/// </summary>
public sealed class TarotDrawer(Random random)
{
    private const int ReversedChoices = 2;

    /// <summary>
    /// Draws one card for each position of <paramref name="spread"/> from <paramref name="deck"/>,
    /// never the same card twice. Each card has a 50 % chance of being reversed.
    /// </summary>
    /// <remarks>
    /// For each position, in order, this calls <c>random.Next(cardsLeft)</c> to pick a card and then
    /// <c>random.Next(2)</c> for its orientation, where 1 means reversed.
    /// </remarks>
    public TarotDraw Draw(TarotSpread spread, IReadOnlyList<TarotCard> deck)
    {
        ArgumentNullException.ThrowIfNull(deck);

        var positions = TarotSpreadPositions.Of(spread);
        if (deck.Count < positions.Count)
        {
            throw new ArgumentException($"The deck has {deck.Count} cards; the spread needs {positions.Count}.", nameof(deck));
        }

        if (deck.Distinct().Count() != deck.Count)
        {
            throw new ArgumentException("The deck has the same card more than once.", nameof(deck));
        }

        var cardsLeft = deck.ToList();
        var drawn = new List<DrawnCard>(positions.Count);
        foreach (var position in positions)
        {
            var card = TakeRandomCard(cardsLeft);
            var isReversed = random.Next(ReversedChoices) == 1;
            drawn.Add(new DrawnCard(position, card, isReversed));
        }

        return new TarotDraw(spread, drawn);
    }

    // Removing the chosen card from the list is what keeps a card from being drawn twice.
    private TarotCard TakeRandomCard(List<TarotCard> cardsLeft)
    {
        var index = random.Next(cardsLeft.Count);
        var card = cardsLeft[index];
        cardsLeft.RemoveAt(index);
        return card;
    }
}
