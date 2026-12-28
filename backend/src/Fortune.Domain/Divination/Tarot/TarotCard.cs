using System.Text.RegularExpressions;

namespace Fortune.Domain.Divination.Tarot;

/// <summary>
/// One of the 78 tarot cards. A Major Arcana card has <see cref="Major"/> set;
/// a Minor Arcana card has <see cref="Suit"/> and <see cref="Rank"/> set.
/// </summary>
public sealed partial record TarotCard
{
    private TarotCard(Arcana arcana, MajorArcanum? major, Suit? suit, MinorRank? rank, string code)
    {
        Arcana = arcana;
        Major = major;
        Suit = suit;
        Rank = rank;
        Code = code;
    }

    public Arcana Arcana { get; }

    public MajorArcanum? Major { get; }

    public Suit? Suit { get; }

    public MinorRank? Rank { get; }

    /// <summary>
    /// A stable snake_case key, such as <c>the_fool</c> or <c>ace_of_wands</c>.
    /// Reading texts are stored under this key, so never change it once it is used.
    /// </summary>
    public string Code { get; }

    public static TarotCard OfMajor(MajorArcanum major)
    {
        if (!Enum.IsDefined(major))
        {
            throw new ArgumentOutOfRangeException(nameof(major));
        }

        return new TarotCard(Arcana.Major, major, suit: null, rank: null, ToSnakeCase(major.ToString()));
    }

    public static TarotCard OfMinor(Suit suit, MinorRank rank)
    {
        if (!Enum.IsDefined(suit))
        {
            throw new ArgumentOutOfRangeException(nameof(suit));
        }

        if (!Enum.IsDefined(rank))
        {
            throw new ArgumentOutOfRangeException(nameof(rank));
        }

        var code = $"{ToSnakeCase(rank.ToString())}_of_{ToSnakeCase(suit.ToString())}";
        return new TarotCard(Arcana.Minor, major: null, suit, rank, code);
    }

    // Inserts "_" before every capital letter except the first, then lowercases: "TheHighPriestess" -> "the_high_priestess".
    private static string ToSnakeCase(string pascalCase) =>
        WordStart().Replace(pascalCase, "_").ToLowerInvariant();

    [GeneratedRegex("(?<!^)(?=[A-Z])", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex WordStart();
}
