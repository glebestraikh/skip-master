namespace SkipMaster.Tests.Fakes;

internal sealed class FixedStrategy(Func<int, bool[]> decideDay) : ISkipStrategy
{
    public string Name => "Fixed strategy";

    public bool[] DecideDay(int day, IReadOnlyStudentHistory history) => decideDay(day);
}
