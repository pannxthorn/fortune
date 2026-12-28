namespace Fortune.Domain.Tests.Divination.Tarot;

/// <summary>
/// A <see cref="Random"/> that returns the given numbers in order, so a test decides every draw.
/// </summary>
internal sealed class ScriptedRandom(params int[] results) : Random
{
    private readonly Queue<int> _results = new(results);

    public override int Next(int maxValue)
    {
        var result = _results.Dequeue();
        if (result < 0 || result >= maxValue)
        {
            throw new InvalidOperationException($"Scripted result {result} is outside 0 to {maxValue - 1}.");
        }

        return result;
    }

    public bool IsUsedUp => _results.Count == 0;
}
