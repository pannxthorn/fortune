using System.Net;
using Fortune.Api.IntegrationTests.Pipeline;
using Fortune.Domain.Common;
using Fortune.Domain.Divination.Tarot;
using Fortune.Infrastructure.Divination.Tarot.Content;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Fortune.Api.IntegrationTests.Divination.Tarot;

/// <summary>
/// docs/01-product-concept.md: anyone can draw tarot cards without signing in.
/// docs/02-architecture.md: the answer holds each reading in Thai and English, whatever Accept-Language says.
/// </summary>
public sealed class DrawTarotCardsEndpointTests(FortuneApiFactory factory)
{
    private const int TheTowerIndex = (int)MajorArcanum.TheTower;
    private const int Reversed = 1;

    private static readonly IReadOnlyList<TarotMeaningEntry> Content = TarotContent.Load();

    [Theory]
    [InlineData("one_card", new[] { SpreadPosition.Only })]
    [InlineData("three_cards", new[] { SpreadPosition.Past, SpreadPosition.Present, SpreadPosition.Future })]
    public async Task Draw_WithoutSigningIn_ReturnsCardsWithReadingsInThaiAndEnglish(string spread, SpreadPosition[] expectedPositions)
    {
        using var client = factory.CreateClient();

        using var response = await client.PostDrawAsync($$"""{ "spread": "{{spread}}" }""", "th");
        var reading = await response.ReadReadingAsync();

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        reading.Cards.Select(card => card.Position).ShouldBe(expectedPositions);
        reading.Cards.Select(card => card.CardCode).ShouldBeUnique(StringComparer.Ordinal);
        reading.Cards.ShouldAllBe(card => TarotDeck.MajorArcana.Any(major => major.Code == card.CardCode));
        foreach (var card in reading.Cards)
        {
            card.Text.ShouldBe(ExpectedText(card.CardCode, card.IsReversed));
        }
    }

    [Theory]
    [InlineData("th")]
    [InlineData("en")]
    [InlineData(null)]
    public async Task Draw_AnyAcceptLanguage_ReturnsBothLanguages(string? language)
    {
        await using var host = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.AddSingleton(new TarotDrawer(new FixedRandom(TheTowerIndex, Reversed)))));
        using var client = host.CreateClient();

        using var response = await client.PostDrawAsync("""{ "spread": "one_card" }""", language);
        var reading = await response.ReadReadingAsync();

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        reading.Cards.ShouldHaveSingleItem().Text.ShouldBe(ExpectedText("the_tower", isReversed: true));
    }

    [Fact]
    public async Task Draw_Response_IsNeverCached()
    {
        using var client = factory.CreateClient();

        using var response = await client.PostDrawAsync("""{ "spread": "one_card" }""", "th");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Headers.CacheControl?.NoStore.ShouldBe(true);
    }

    [Fact]
    public async Task Draw_TheTowerReversed_ReturnsTextThatStandsOnItsOwn()
    {
        var expected = new LocalizedText(
            "อาจมีปัญหาหรือเรื่องพลิกผันเข้ามา แต่ไม่รุนแรงนัก คุณอาจรู้สึกถูกจำกัดหรือถูกกดดันจากการควบคุมของผู้อื่น ลองหาทางทวงอิสรภาพคืนมา",
            "Trouble or a sudden turn of events may come, but it will not be severe. You may feel hemmed in or pressed down by someone else's control. Look for ways to win back your freedom.");
        await using var host = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.AddSingleton(new TarotDrawer(new FixedRandom(TheTowerIndex, Reversed)))));
        using var client = host.CreateClient();

        using var response = await client.PostDrawAsync("""{ "spread": "one_card" }""", "en");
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

    private static LocalizedText ExpectedText(string cardCode, bool isReversed)
    {
        var entry = Content.Single(entry => string.Equals(entry.CardCode, cardCode, StringComparison.Ordinal) && entry.IsReversed == isReversed);
        return new LocalizedText(entry.TextTh, entry.TextEn);
    }
}
