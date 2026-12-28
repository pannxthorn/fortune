using System.ComponentModel.DataAnnotations;
using Fortune.Domain.Common;
using Fortune.Domain.Divination.Tarot;
using Mediator;

namespace Fortune.Application.Divination.Tarot;

/// <summary>
/// Draws the cards of a spread and returns their readings in <paramref name="Language"/>.
/// It is a query because nothing is saved: a free draw does not know who the user is.
/// </summary>
/// <param name="Spread">Nullable so that a request without a spread fails validation instead of drawing one card.</param>
/// <param name="Language">The language of the reading texts.</param>
public sealed record DrawTarotCardsQuery(
    [property: Required] TarotSpread? Spread,
    Language Language) : IQuery<Result<TarotReading>>;
