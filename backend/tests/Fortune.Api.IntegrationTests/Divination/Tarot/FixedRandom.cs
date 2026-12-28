namespace Fortune.Api.IntegrationTests.Divination.Tarot;

/// <summary>
/// A <see cref="Random"/> that returns the given numbers in order, so a test decides which cards are drawn.
/// </summary>
internal sealed class FixedRandom(params int[] results) : Random
{
    private readonly Queue<int> _results = new(results);

    public override int Next(int maxValue) => _results.Dequeue();
}
