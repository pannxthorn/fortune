namespace Fortune.Infrastructure.Divination.Tarot.Content;

/// <summary>
/// One card in a content file. <see cref="Waite"/> keeps the original wording for reviewers
/// and is not stored in the database.
/// </summary>
public sealed record TarotContentCard(
    string? Code,
    TarotContentWaiteQuote? Waite,
    TarotContentText? Upright,
    TarotContentText? Reversed);
