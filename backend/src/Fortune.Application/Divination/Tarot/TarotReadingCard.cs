using Fortune.Domain.Common;
using Fortune.Domain.Divination.Tarot;

namespace Fortune.Application.Divination.Tarot;

/// <summary>
/// One drawn card with its reading. The app shows the card's name and picture from <see cref="CardCode"/>.
/// <see cref="Text"/> holds both languages, so switching language on a result keeps the same cards.
/// </summary>
public sealed record TarotReadingCard(SpreadPosition Position, string CardCode, bool IsReversed, LocalizedText Text);
