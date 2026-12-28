using Fortune.Application.Persistence;
using Fortune.Domain.Common;
using Fortune.Domain.Divination.Tarot;
using Mediator;

namespace Fortune.Application.Divination.Tarot;

public sealed class DrawTarotCardsHandler(TarotDrawer drawer, IReadDbConnection database)
    : IQueryHandler<DrawTarotCardsQuery, Result<TarotReading>>
{
    private const string MeaningsSql = """
        SELECT card_code, is_reversed, text_th, text_en
        FROM divination.tarot_card_meanings
        WHERE card_code = ANY(@CardCodes)
        """;

    /// <summary>The cards that have readings. Becomes <see cref="TarotDeck.All"/> once the Minor Arcana texts exist.</summary>
    private static readonly IReadOnlyList<TarotCard> Deck = TarotDeck.MajorArcana;

    public async ValueTask<Result<TarotReading>> Handle(DrawTarotCardsQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        // The validation behaviour has already rejected a query without a spread.
        var draw = drawer.Draw(query.Spread!.Value, Deck);
        var cardCodes = draw.Cards.Select(drawn => drawn.Card.Code).ToArray();
        var meanings = await database.QueryAsync<MeaningRow>(MeaningsSql, new { CardCodes = cardCodes }, cancellationToken);

        var cards = draw.Cards.Select(drawn => ToReadingCard(drawn, meanings, query.Language)).ToList();
        return Result.Ok(new TarotReading(draw.Spread, cards));
    }

    private static TarotReadingCard ToReadingCard(DrawnCard drawn, IReadOnlyList<MeaningRow> meanings, Language language)
    {
        var meaning = meanings.SingleOrDefault(row =>
            string.Equals(row.CardCode, drawn.Card.Code, StringComparison.Ordinal) && row.IsReversed == drawn.IsReversed);

        // Seeding checks that every card in the content files has both orientations, so this means the
        // database was not seeded or the deck has cards without content: a bug, not an expected outcome.
        if (meaning is null)
        {
            throw new InvalidOperationException($"No reading text for {drawn.Card.Code} (reversed: {drawn.IsReversed}).");
        }

        var text = language switch
        {
            Language.Thai => meaning.TextTh,
            Language.English => meaning.TextEn,
            _ => throw new ArgumentOutOfRangeException(nameof(language), language, message: null),
        };
        return new TarotReadingCard(drawn.Position, drawn.Card.Code, drawn.IsReversed, text);
    }

    // Filled by Dapper from the snake_case columns.
    private sealed class MeaningRow
    {
        public string CardCode { get; init; } = string.Empty;

        public bool IsReversed { get; init; }

        public string TextTh { get; init; } = string.Empty;

        public string TextEn { get; init; } = string.Empty;
    }
}
