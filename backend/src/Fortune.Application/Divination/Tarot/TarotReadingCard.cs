using Fortune.Domain.Divination.Tarot;

namespace Fortune.Application.Divination.Tarot;

/// <summary>
/// One drawn card with its reading. The app shows the card's name and picture from <see cref="CardCode"/>.
/// </summary>
public sealed record TarotReadingCard(SpreadPosition Position, string CardCode, bool IsReversed, string Text);
