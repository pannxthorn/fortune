using Fortune.Domain.Divination.Tarot;
using Fortune.Infrastructure.Divination.Tarot.Content;

namespace Fortune.Api.IntegrationTests.Divination.Tarot;

public sealed class TarotContentTests
{
    private const string FileName = "sample.json";

    [Fact]
    public void Load_EveryMajorArcanum_HasUprightAndReversedTextInThaiAndEnglish()
    {
        var entries = TarotContent.Load();

        foreach (var card in TarotDeck.MajorArcana)
        {
            foreach (var isReversed in new[] { false, true })
            {
                var entry = entries.SingleOrDefault(entry => string.Equals(entry.CardCode, card.Code, StringComparison.Ordinal) && entry.IsReversed == isReversed);
                entry.ShouldNotBeNull($"{card.Code} (reversed: {isReversed}) has no reading");
                entry.TextTh.ShouldNotBeNullOrWhiteSpace();
                entry.TextEn.ShouldNotBeNullOrWhiteSpace();
            }
        }
    }

    [Fact]
    public void Load_MajorArcana_NamesWaiteAsTheSource()
    {
        var entries = TarotContent.Load();

        entries.Count.ShouldBe(44);
        entries.ShouldAllBe(entry => entry.Source.StartsWith("A. E. Waite, The Pictorial Key to the Tarot", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("""{ "th": "", "en": "Folly." }""", "the_fool: upright th text is missing")]
    [InlineData("""{ "th": "   ", "en": "Folly." }""", "the_fool: upright th text is missing")]
    [InlineData("""{ "th": "ความเขลา" }""", "the_fool: upright en text is missing")]
    [InlineData("null", "the_fool: upright text is missing")]
    public void FindProblems_UprightTextMissingALanguage_IsReported(string upright, string expected)
    {
        var file = TarotContent.Parse(SampleFile(SampleCard("the_fool", upright: upright)));

        var problems = TarotContent.FindProblems([(FileName, file)]);

        problems.ShouldBe([$"{FileName}: {expected}"]);
    }

    [Fact]
    public void FindProblems_ReversedTextMissingALanguage_IsReported()
    {
        var file = TarotContent.Parse(SampleFile(SampleCard("the_fool", reversed: """{ "th": "ความประมาท", "en": "" }""")));

        var problems = TarotContent.FindProblems([(FileName, file)]);

        problems.ShouldBe([$"{FileName}: the_fool: reversed en text is missing"]);
    }

    [Fact]
    public void FindProblems_UnknownCardCode_IsReported()
    {
        var file = TarotContent.Parse(SampleFile(SampleCard("the_joker")));

        var problems = TarotContent.FindProblems([(FileName, file)]);

        problems.ShouldBe([$"{FileName}: the_joker: not a card code"]);
    }

    [Fact]
    public void FindProblems_CardInTwoFiles_IsReported()
    {
        var file = TarotContent.Parse(SampleFile(SampleCard("the_fool")));

        var problems = TarotContent.FindProblems([(FileName, file), ("other.json", file)]);

        problems.ShouldBe(["other.json: the_fool: appears more than once"]);
    }

    [Fact]
    public void FindProblems_NoSource_IsReported()
    {
        var file = TarotContent.Parse(SampleFile(SampleCard("the_fool"), source: "\"\""));

        var problems = TarotContent.FindProblems([(FileName, file)]);

        problems.ShouldBe([$"{FileName}: source is missing"]);
    }

    [Fact]
    public void Parse_MisspelledProperty_Throws()
    {
        var json = SampleFile(SampleCard("the_fool", upright: """{ "th": "ความเขลา", "eng": "Folly." }"""));

        Should.Throw<System.Text.Json.JsonException>(() => TarotContent.Parse(json));
    }

    private static string SampleFile(string card, string source = "\"A. E. Waite\"") =>
        $$"""{ "source": {{source}}, "cards": [ {{card}} ] }""";

    private static string SampleCard(
        string code,
        string upright = """{ "th": "ความเขลา", "en": "Folly." }""",
        string reversed = """{ "th": "ความประมาท", "en": "Negligence." }""") =>
        $$"""{ "code": "{{code}}", "upright": {{upright}}, "reversed": {{reversed}} }""";
}
