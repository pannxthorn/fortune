using Fortune.Domain.Divination.Tarot;

namespace Fortune.Domain.Tests.Divination.Tarot;

public sealed class TarotDrawerTests
{
    private const int Upright = 0;
    private const int Reversed = 1;

    [Theory]
    [InlineData(TarotSpread.OneCard, new[] { SpreadPosition.Only })]
    [InlineData(TarotSpread.ThreeCards, new[] { SpreadPosition.Past, SpreadPosition.Present, SpreadPosition.Future })]
    public void Draw_GivesOneCardPerPositionInSpreadOrder(TarotSpread spread, SpreadPosition[] expectedPositions)
    {
        var drawer = new TarotDrawer(new Random(1));

        var draw = drawer.Draw(spread, TarotDeck.All);

        draw.Spread.ShouldBe(spread);
        draw.Cards.Select(card => card.Position).ShouldBe(expectedPositions);
    }

    [Fact]
    public void Draw_WithScriptedRandom_GivesExpectedCards()
    {
        // Each card takes two numbers: its index among the cards left, then 0 (upright) or 1 (reversed).
        // After a card is taken the later cards move up by one, so index 0 the third time is still The Fool.
        var random = new ScriptedRandom(3, Upright, 8, Reversed, 0, Reversed);
        var drawer = new TarotDrawer(random);

        var draw = drawer.Draw(TarotSpread.ThreeCards, TarotDeck.MajorArcana);

        draw.Cards.ShouldBe(
        [
            new DrawnCard(SpreadPosition.Past, TarotCard.OfMajor(MajorArcanum.TheEmpress), IsReversed: false),
            new DrawnCard(SpreadPosition.Present, TarotCard.OfMajor(MajorArcanum.TheHermit), IsReversed: true),
            new DrawnCard(SpreadPosition.Future, TarotCard.OfMajor(MajorArcanum.TheFool), IsReversed: true),
        ]);
        random.IsUsedUp.ShouldBeTrue();
    }

    [Fact]
    public void Draw_SameIndexEveryTime_NeverRepeatsACard()
    {
        var random = new ScriptedRandom(0, Upright, 0, Upright, 0, Upright);
        var drawer = new TarotDrawer(random);

        var draw = drawer.Draw(TarotSpread.ThreeCards, TarotDeck.MajorArcana);

        draw.Cards.Select(card => card.Card.Major).ShouldBe(
            [MajorArcanum.TheFool, MajorArcanum.TheMagician, MajorArcanum.TheHighPriestess]);
    }

    [Fact]
    public void Draw_ManyTimes_NeverRepeatsACardWithinADraw()
    {
        var drawer = new TarotDrawer(new Random(2026));

        for (var i = 0; i < 1000; i++)
        {
            var draw = drawer.Draw(TarotSpread.ThreeCards, TarotDeck.All);

            draw.Cards.Select(card => card.Card).Distinct().Count().ShouldBe(3);
        }
    }

    [Fact]
    public void Draw_FromMajorArcana_OnlyGivesMajorCards()
    {
        var drawer = new TarotDrawer(new Random(2026));

        for (var i = 0; i < 1000; i++)
        {
            var draw = drawer.Draw(TarotSpread.ThreeCards, TarotDeck.MajorArcana);

            draw.Cards.ShouldAllBe(card => card.Card.Arcana == Arcana.Major);
        }
    }

    [Fact]
    public void Draw_ManyTimes_ReversesAboutHalfTheCards()
    {
        var drawer = new TarotDrawer(new Random(2026));

        var reversedCount = Enumerable.Range(0, 10_000)
            .Count(_ => drawer.Draw(TarotSpread.OneCard, TarotDeck.All).Cards[0].IsReversed);

        reversedCount.ShouldBeInRange(4_700, 5_300);
    }

    [Fact]
    public void Draw_DeckSmallerThanSpread_Throws()
    {
        var drawer = new TarotDrawer(new Random(1));
        TarotCard[] twoCards = [TarotCard.OfMajor(MajorArcanum.TheFool), TarotCard.OfMajor(MajorArcanum.TheSun)];

        Should.Throw<ArgumentException>(() => drawer.Draw(TarotSpread.ThreeCards, twoCards));
    }

    [Fact]
    public void Draw_DeckWithRepeatedCard_Throws()
    {
        var drawer = new TarotDrawer(new Random(1));
        var fool = TarotCard.OfMajor(MajorArcanum.TheFool);
        TarotCard[] deck = [fool, fool, TarotCard.OfMajor(MajorArcanum.TheSun)];

        Should.Throw<ArgumentException>(() => drawer.Draw(TarotSpread.ThreeCards, deck));
    }

    [Fact]
    public void Draw_UnknownSpread_Throws()
    {
        var drawer = new TarotDrawer(new Random(1));
        var unknown = (TarotSpread)99;

        Should.Throw<ArgumentOutOfRangeException>(() => drawer.Draw(unknown, TarotDeck.All));
    }
}
