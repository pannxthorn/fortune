using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Fortune.Domain.Divination.Tarot;

namespace Fortune.Infrastructure.Divination.Tarot.Content;

/// <summary>
/// Reads and checks the tarot content files, which are embedded in this assembly
/// (see Fortune.Infrastructure.csproj).
/// </summary>
public static class TarotContent
{
    public const string ResourcePrefix = "Fortune.Content.Tarot.";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };

    private static readonly HashSet<string> KnownCardCodes =
        [.. TarotDeck.All.Select(card => card.Code)];

    /// <summary>
    /// Every reading in every embedded tarot content file.
    /// Throws when a file has a problem, so broken content never reaches the database.
    /// </summary>
    public static IReadOnlyList<TarotMeaningEntry> Load()
    {
        var files = ReadEmbeddedFiles();
        var problems = FindProblems(files);
        if (problems.Count > 0)
        {
            throw new InvalidOperationException(
                "The tarot content files have problems:" + Environment.NewLine + string.Join(Environment.NewLine, problems));
        }

        return [.. files.SelectMany(file => ToEntries(file.Content))];
    }

    public static TarotContentFile Parse(string json) =>
        JsonSerializer.Deserialize<TarotContentFile>(json, JsonOptions)
        ?? throw new JsonException("The content file is empty.");

    /// <summary>
    /// Lists everything wrong with the files: a missing source, an unknown or repeated card code,
    /// a missing orientation, or a text that is missing one of the two languages.
    /// </summary>
    public static IReadOnlyList<string> FindProblems(IReadOnlyList<(string Name, TarotContentFile Content)> files)
    {
        ArgumentNullException.ThrowIfNull(files);

        var problems = new List<string>();
        var seenCodes = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (name, content) in files)
        {
            if (string.IsNullOrWhiteSpace(content.Source))
            {
                problems.Add($"{name}: source is missing");
            }

            foreach (var card in content.Cards ?? [])
            {
                problems.AddRange(FindCardProblems(name, card, seenCodes));
            }
        }

        return problems;
    }

    private static IEnumerable<string> FindCardProblems(string fileName, TarotContentCard card, HashSet<string> seenCodes)
    {
        var where = $"{fileName}: {card.Code ?? "(no code)"}";
        if (card.Code is null || !KnownCardCodes.Contains(card.Code))
        {
            yield return $"{where}: not a card code";
        }
        else if (!seenCodes.Add(card.Code))
        {
            yield return $"{where}: appears more than once";
        }

        foreach (var problem in FindTextProblems(card.Upright).Concat(FindTextProblems(card.Reversed).Select(Reversed)))
        {
            yield return $"{where}: {problem}";
        }
    }

    private static IEnumerable<string> FindTextProblems(TarotContentText? text)
    {
        if (text is null)
        {
            yield return "upright text is missing";
            yield break;
        }

        if (string.IsNullOrWhiteSpace(text.Th))
        {
            yield return "upright th text is missing";
        }

        if (string.IsNullOrWhiteSpace(text.En))
        {
            yield return "upright en text is missing";
        }
    }

    private static string Reversed(string uprightProblem) =>
        uprightProblem.Replace("upright", "reversed", StringComparison.Ordinal);

    private static IEnumerable<TarotMeaningEntry> ToEntries(TarotContentFile file)
    {
        // FindProblems has already checked that none of these values is null or blank.
        foreach (var card in file.Cards ?? [])
        {
            yield return new TarotMeaningEntry(card.Code!, IsReversed: false, card.Upright!.Th!, card.Upright.En!, file.Source!);
            yield return new TarotMeaningEntry(card.Code!, IsReversed: true, card.Reversed!.Th!, card.Reversed.En!, file.Source!);
        }
    }

    private static List<(string Name, TarotContentFile Content)> ReadEmbeddedFiles()
    {
        var assembly = typeof(TarotContent).Assembly;
        var names = assembly.GetManifestResourceNames()
            .Where(name => name.StartsWith(ResourcePrefix, StringComparison.Ordinal))
            .Order(StringComparer.Ordinal);

        return [.. names.Select(name => (name, Parse(ReadResource(assembly, name))))];
    }

    private static string ReadResource(Assembly assembly, string name)
    {
        using var stream = assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"Embedded resource {name} was not found.");
        using var reader = new StreamReader(stream);

        return reader.ReadToEnd();
    }
}
