using SkipMaster.Student.Model;

namespace SkipMaster.Tests;

[Trait("Category", "Core")]
public sealed class PredictionStrategyTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ConstantHistory(bool asked)
    {
        bool[] decision = DecideOnDay16((_, _) => asked);

        Assert.Equal(Enumerable.Repeat(asked, 6), decision);
    }

    [Fact]
    public void MixedHistory()
    {
        bool[] decision = DecideOnDay16((day, subject) =>
            subject == Subject.Calculus ||
            (day > 1 && subject is Subject.LinearAlgebra or Subject.Physics));

        Assert.Equal([true, true, false, false, true, false], decision);
    }

    [Theory]
    [InlineData(Subject.Calculus)]
    [InlineData(Subject.LinearAlgebra)]
    [InlineData(Subject.DiscreteMath)]
    [InlineData(Subject.Programming)]
    [InlineData(Subject.Physics)]
    [InlineData(Subject.English)]
    public void EachSubjectIsIndependent(Subject askingSubject)
    {
        bool[] decision = DecideOnDay16((_, subject) => subject == askingSubject);

        bool[] expected = new bool[SubjectInfo.Count];
        expected[(int)askingSubject] = true;
        Assert.Equal(expected, decision);
    }

    private static bool[] DecideOnDay16(Func<int, Subject, bool> wasAsked)
    {
        PredictionStrategy strategy = new();
        StudentHistory history = new();

        for (int day = 1; day <= 15; day++)
        {
            Assert.Equal([true, true, true, true, true, true], strategy.DecideDay(day, history));
            history.StartDay();

            foreach (Subject subject in Enum.GetValues<Subject>())
            {
                history.RecordAttendance(day, (int)subject, wasAsked(day, subject));
            }
        }

        return strategy.DecideDay(16, history);
    }
}
