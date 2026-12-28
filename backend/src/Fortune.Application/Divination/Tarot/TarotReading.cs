using Fortune.Domain.Divination.Tarot;

namespace Fortune.Application.Divination.Tarot;

/// <summary>
/// The answer to a draw. <see cref="Cards"/> follows the order of the spread's positions.
/// </summary>
public sealed record TarotReading(TarotSpread Spread, IReadOnlyList<TarotReadingCard> Cards);
