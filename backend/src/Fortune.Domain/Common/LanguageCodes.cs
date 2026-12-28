namespace Fortune.Domain.Common;

/// <summary>
/// ISO 639-1 codes of the supported languages, as used in the Accept-Language header and the frontend.
/// </summary>
public static class LanguageCodes
{
    public const string Thai = "th";
    public const string English = "en";

    /// <summary>The language used when a request asks for none of the supported languages.</summary>
    public const Language Default = Language.Thai;

    public static string ToCode(this Language language) => language switch
    {
        Language.Thai => Thai,
        Language.English => English,
        _ => throw new ArgumentOutOfRangeException(nameof(language), language, message: null),
    };

    public static Language FromCode(string? code) => code switch
    {
        Thai => Language.Thai,
        English => Language.English,
        _ => Default,
    };
}
