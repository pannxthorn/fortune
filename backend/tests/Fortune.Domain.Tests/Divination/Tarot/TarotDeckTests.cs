using Fortune.Domain.Divination.Tarot;

namespace Fortune.Domain.Tests.Divination.Tarot;

public sealed class TarotDeckTests
{
    [Fact]
    public void All_Has78DistinctCards()
    {
        var cards = TarotDeck.All;

        cards.Count.ShouldBe(78);
        cards.Distinct().Count().ShouldBe(78);
        cards.Select(card => card.Code).Distinct(StringComparer.Ordinal).Count().ShouldBe(78);
    }

    [Fact]
    public void All_Has22MajorAnd14CardsInEachSuit()
    {
        var cards = TarotDeck.All;

        cards.Count(card => card.Arcana == Arcana.Major).ShouldBe(22);
        foreach (var suit in Enum.GetValues<Suit>())
        {
            cards.Count(card => card.Suit == suit).ShouldBe(14);
        }
    }

    [Fact]
    public void All_StartsWithMajorArcanaInWaiteOrder()
    {
        var firstCards = TarotDeck.All.Take(22).Select(card => card.Major);

        firstCards.ShouldBe(Enum.GetValues<MajorArcanum>().Cast<MajorArcanum?>());
    }

    [Fact]
    public void MajorArcana_HasOnlyThe22MajorCards()
    {
        var cards = TarotDeck.MajorArcana;

        cards.Count.ShouldBe(22);
        cards.ShouldAllBe(card => card.Arcana == Arcana.Major);
    }

    [Theory]
    [InlineData(MajorArcanum.TheFool, 0)]
    [InlineData(MajorArcanum.Strength, 8)]
    [InlineData(MajorArcanum.Justice, 11)]
    [InlineData(MajorArcanum.TheWorld, 21)]
    public void MajorArcanum_UsesWaiteNumbering(MajorArcanum major, int expectedNumber)
    {
        var number = (int)major;

        number.ShouldBe(expectedNumber);
    }

    [Theory]
    [InlineData(MajorArcanum.TheFool, "the_fool")]
    [InlineData(MajorArcanum.TheHighPriestess, "the_high_priestess")]
    [InlineData(MajorArcanum.WheelOfFortune, "wheel_of_fortune")]
    [InlineData(MajorArcanum.Death, "death")]
    public void OfMajor_GivesSnakeCaseCode(MajorArcanum major, string expectedCode)
    {
        var card = TarotCard.OfMajor(major);

        card.Code.ShouldBe(expectedCode);
    }

    [Theory]
    [InlineData(Suit.Wands, MinorRank.Ace, "ace_of_wands")]
    [InlineData(Suit.Cups, MinorRank.Ten, "ten_of_cups")]
    [InlineData(Suit.Swords, MinorRank.Knight, "knight_of_swords")]
    [InlineData(Suit.Pentacles, MinorRank.King, "king_of_pentacles")]
    public void OfMinor_GivesRankOfSuitCode(Suit suit, MinorRank rank, string expectedCode)
    {
        var card = TarotCard.OfMinor(suit, rank);

        card.Code.ShouldBe(expectedCode);
    }

    [Fact]
    public void OfMajor_UnknownValue_Throws()
    {
        var unknown = (MajorArcanum)22;

        Should.Throw<ArgumentOutOfRangeException>(() => TarotCard.OfMajor(unknown));
    }
}
