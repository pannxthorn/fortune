namespace Fortune.Domain.Divination.Tarot;

/// <summary>
/// A card as it came out of a draw: where it lies in the spread and whether it is upside down.
/// </summary>
public sealed record DrawnCard(SpreadPosition Position, TarotCard Card, bool IsReversed);
