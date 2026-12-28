namespace Fortune.Domain.Divination.Tarot;

/// <summary>
/// The fixed reading text for one card in one orientation, in Thai and English.
/// Rows are loaded from the content files by the seeder; users never write them.
/// </summary>
public sealed class TarotCardMeaning(string cardCode, bool isReversed, string textTh, string textEn, string source)
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();

    /// <summary>The card's <see cref="TarotCard.Code"/>, such as <c>the_fool</c>.</summary>
    public string CardCode { get; private set; } = cardCode;

    public bool IsReversed { get; private set; } = isReversed;

    public string TextTh { get; private set; } = textTh;

    public string TextEn { get; private set; } = textEn;

    /// <summary>The public-domain text this reading was rewritten from.</summary>
    public string Source { get; private set; } = source;

    public void ChangeContent(string textTh, string textEn, string source)
    {
        TextTh = textTh;
        TextEn = textEn;
        Source = source;
    }
}
