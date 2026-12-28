using Fortune.Domain.Divination.Tarot;

namespace Fortune.Api.Divination;

/// <summary>The JSON body of a draw, such as <c>{ "spread": "three_cards" }</c>.</summary>
public sealed record DrawTarotCardsRequest(TarotSpread? Spread);
