namespace Fortune.Infrastructure.Divination.Tarot.Content;

/// <summary>
/// The shape of a tarot content file such as <c>major-arcana.json</c>.
/// Every property is nullable because the file is checked after it is read,
/// so a missing value becomes a clear problem message instead of an exception.
/// </summary>
public sealed record TarotContentFile(string? Source, IReadOnlyList<TarotContentCard>? Cards);
