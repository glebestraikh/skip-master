namespace SkipMaster.Tests;

public sealed class SemesterTests
{
    [Theory]
    [InlineData(true, true, 1, false)]
    [InlineData(true, false, 1, false)]
    [InlineData(false, true, 0, true)]
    [InlineData(false, false, 2, false)]
    public void FirstLessonHandlesEveryAttendanceAndQuestionCombination(
        bool attends, bool asked, int expectedPleasure, bool expectedExpulsion)
    {
        // Given
        SequenceRandom random = CreateRandom(asked ? 1 : 0);
        StudentHistory history = new();
        Semester semester = new(random, new FixedStrategy(_ => attends), history);

        // When
        semester.NextDay();

        // Then
        Assert.Equal(expectedPleasure, semester.Pleasure);
        Assert.Equal(expectedExpulsion, semester.IsExpelled);
        Assert.Equal(attends, history.Attended(1, Subject.Calculus));
        Assert.Equal(attends ? (bool?)asked : null, history.WasAsked(1, Subject.Calculus));
        random.AssertExhausted();
    }

    [Fact]
    public void CopyRuleReadsPreviousDayEvenAfterTheSourceChangesToday()
    {
        // Given
        SequenceRandom random = CreateRandom(1, 0, 1);
        StudentHistory history = new();
        Semester semester = new(random, new FixedStrategy(_ => true), history);

        // When
        for (int day = 1; day <= 3; day++)
        {
            semester.NextDay();
        }

        // Then
        Assert.Equal(true, history.WasAsked(1, Subject.Calculus));
        Assert.Equal(false, history.WasAsked(1, Subject.LinearAlgebra));
        Assert.Equal(false, history.WasAsked(2, Subject.Calculus));
        Assert.Equal(true, history.WasAsked(2, Subject.LinearAlgebra));
        Assert.Equal(false, history.WasAsked(3, Subject.LinearAlgebra));
        random.AssertExhausted();
    }

    [Fact]
    public void ExpulsionErasesAccumulatedPleasureAndPreventsAnotherDay()
    {
        // Given
        SequenceRandom random = CreateRandom(0, 1);
        StudentHistory history = new();
        List<int> decisions = [];
        Semester semester = new(random, new FixedStrategy(day =>
        {
            decisions.Add(day);
            return false;
        }), history);

        semester.NextDay();
        Assert.Equal(2, semester.Pleasure);

        // When
        semester.NextDay();

        // Then
        Assert.True(semester.IsExpelled);
        Assert.Equal(0, semester.Pleasure);

        Assert.Throws<InvalidOperationException>(semester.NextDay);
        Assert.Equal(2, semester.Day);
        Assert.Equal(0, semester.Pleasure);
        Assert.Equal([1, 2], decisions);
        random.AssertExhausted();
    }

    private static SequenceRandom CreateRandom(params int[] coinFlips)
    {
        // Calculus flips a coin. The other five teachers copy yesterday's calculus.
        List<int> draws = [(int)QuestionRule.CoinFlip, 0, 1];
        for (int subject = 1; subject < Semester.SubjectCount; subject++)
        {
            draws.AddRange([(int)QuestionRule.CopyYesterday, 0, 1]);
        }

        draws.AddRange(coinFlips);
        return new SequenceRandom(draws.ToArray());
    }

    private sealed class FixedStrategy(Func<int, bool> attendsCalculus) : ISkipStrategy
    {
        public string Name => "Fixed attendance";

        public bool[] DecideDay(int day, IReadOnlyStudentHistory history) =>
            [attendsCalculus(day), true, true, true, true, true];
    }
}
