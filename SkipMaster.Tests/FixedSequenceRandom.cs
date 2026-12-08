namespace SkipMaster.Tests;

internal sealed class FixedSequenceRandom(params int[] values) : Random(0)
{
    private readonly Queue<int> _values = new(values);

    public override int Next(int maxValue) => Next(0, maxValue);

    public override int Next(int minValue, int maxValue)
    {
        Assert.True(_values.TryDequeue(out int value), "Unexpected random draw.");
        Assert.InRange(value, minValue, maxValue - 1);
        return value;
    }

    public void AssertExhausted() => Assert.Empty(_values);
}
