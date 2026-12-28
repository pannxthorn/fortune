using System.Net;
using Fortune.Api.IntegrationTests.Pipeline;
using Fortune.Domain.Divination.Tarot;
using Fortune.Infrastructure.Divination.Tarot.Content;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Fortune.Api.IntegrationTests.Divination.Tarot;

/// <summary>
/// docs/01-product-concept.md: anyone can draw tarot cards without signing in, in Thai or English.
/// </summary>
public sealed class DrawTarotCardsEndpointTests(FortuneApiFactory factory)
{
    private const int TheTowerIndex = (int)MajorArcanum.TheTower;
    private const int Reversed = 1;

    private static readonly IReadOnlyList<TarotMeaningEntry> Content = TarotContent.Load();

    [Theory]
    [InlineData("one_card", "th", new[] { SpreadPosition.Only })]
    [InlineData("one_card", "en", new[] { SpreadPosition.Only })]
    [InlineData("three_cards", "th", new[] { SpreadPosition.Past, SpreadPosition.Present, SpreadPosition.Future })]
    [InlineData("three_cards", "en", new[] { SpreadPosition.Past, SpreadPosition.Present, SpreadPosition.Future })]
    public async Task Draw_WithoutSigningIn_ReturnsCardsWithReadingsInTheRequestedLanguage(
        string spread,
        string language,
        SpreadPosition[] expectedPositions)
    {
        using var client = factory.CreateClient();

        using var response = await client.PostDrawAsync($$"""{ "spread": "{{spread}}" }""", language);
        var reading = await response.ReadReadingAsync();

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.Headers.ContentLanguage.ShouldBe([language]);
        reading.Cards.Select(card => card.Position).ShouldBe(expectedPositions);
        reading.Cards.Select(card => card.CardCode).ShouldBeUnique(StringComparer.Ordinal);
        reading.Cards.ShouldAllBe(card => TarotDeck.MajorArcana.Any(major => major.Code == card.CardCode));
        foreach (var card in reading.Cards)
        {
            card.Text.ShouldBe(ExpectedText(card.CardCode, card.IsReversed, language));
        }
    }

    [Fact]
    public async Task Draw_Response_IsNeverCached()
    {
        using var client = factory.CreateClient();

        using var response = await client.PostDrawAsync("""{ "spread": "one_card" }""", "th");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Headers.CacheControl?.NoStore.ShouldBe(true);
    }

    [Theory]
    [InlineData("th", "อาจมีปัญหาหรือเรื่องพลิกผันเข้ามา แต่ไม่รุนแรงนัก คุณอาจรู้สึกถูกจำกัดหรือถูกกดดันจากการควบคุมของผู้อื่น ลองหาทางทวงอิสรภาพคืนมา")]
    [InlineData("en", "Trouble or a sudden turn of events may come, but it will not be severe. You may feel hemmed in or pressed down by someone else's control. Look for ways to win back your freedom.")]
    public async Task Draw_TheTowerReversed_ReturnsTextThatStandsOnItsOwn(string language, string expected)
    {
        await using var host = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.AddSingleton(new TarotDrawer(new FixedRandom(TheTowerIndex, Reversed)))));
        using var client = host.CreateClient();

        using var response = await client.PostDrawAsync("""{ "spread": "one_card" }""", language);
        var reading = await response.ReadReadingAsync();

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        reading.Spread.ShouldBe(TarotSpread.OneCard);
        var card = reading.Cards.ShouldHaveSingleItem();
        card.CardCode.ShouldBe("the_tower");
        card.IsReversed.ShouldBeTrue();
        card.Text.ShouldBe(expected);
    }

    [Fact]
    public async Task Draw_WithoutSpread_ReturnsValidationProblem()
    {
        using var client = factory.CreateClient();

        using var response = await client.PostDrawAsync("{}", "en");
        var problem = await response.ReadProblemAsync();

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        problem.GetString("code").ShouldBe("validation_failed");
        problem.GetProperty("errors").TryGetProperty("spread", out _).ShouldBeTrue();
    }

    [Theory]
    [InlineData("""{ "spread": "five_cards" }""")]
    [InlineData("""{ "spread": 1 }""")]
    public async Task Draw_UnknownSpread_ReturnsBadRequest(string body)
    {
        using var client = factory.CreateClient();

        using var response = await client.PostDrawAsync(body, "en");
        var problem = await response.ReadProblemAsync();

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        problem.GetString("code").ShouldBe("bad_request");
    }

    private static string ExpectedText(string cardCode, bool isReversed, string language)
    {
        var entry = Content.Single(entry => string.Equals(entry.CardCode, cardCode, StringComparison.Ordinal) && entry.IsReversed == isReversed);
        return string.Equals(language, "en", StringComparison.Ordinal) ? entry.TextEn : entry.TextTh;
    }
}
