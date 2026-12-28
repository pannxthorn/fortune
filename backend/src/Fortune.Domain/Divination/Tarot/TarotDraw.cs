namespace Fortune.Domain.Divination.Tarot;

/// <summary>
/// The result of one draw. <see cref="Cards"/> follows the order of the spread's positions.
/// </summary>
public sealed record TarotDraw(TarotSpread Spread, IReadOnlyList<DrawnCard> Cards);
