namespace Fortune.Infrastructure.Divination.Tarot.Content;

/// <summary>One checked reading from a content file, ready to be stored.</summary>
public sealed record TarotMeaningEntry(string CardCode, bool IsReversed, string TextTh, string TextEn, string Source);
