namespace Fortune.Domain.Divination.Tarot;

/// <summary>
/// The place of a card in a spread. The meaning of the position is shown with the card.
/// </summary>
public enum SpreadPosition
{
    /// <summary>The only card of a one-card spread.</summary>
    Only,

    Past,

    Present,

    Future,
}
