namespace SkipMaster.Tests;

public sealed class PredictionStrategyTests
{
    [Fact]
    public void EmptyHistoryOnFirstDayMeansAttendEverySubject()
    {
        // Given
        PredictionStrategy strategy = new();
        StudentHistory history = new();

        // When
        bool[] decision = strategy.DecideDay(1, history);

        // Then
        Assert.Equal([true, true, true, true, true, true], decision);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ConstantObservationsLeadToTheExpectedDecision(bool asked)
    {
        // Given: the same observation on every subject and day.
        // When
        bool[] decision = DecideAfterLearning((_, _) => asked);

        // Then
        Assert.Equal(Enumerable.Repeat(asked, 6), decision);
    }

    [Fact]
    public void MixedHistoryGivesDifferentDecisionsForAllSixSubjects()
    {
        // Given: calculus always asks; linear algebra and physics copy its previous day.
        // When
        bool[] decision = DecideAfterLearning((day, subject) =>
            subject == Subject.Calculus ||
            (day > 1 && subject is (Subject.LinearAlgebra or Subject.Physics)));

        // Then
        Assert.Equal([true, true, false, false, true, false], decision);
    }

    private static bool[] DecideAfterLearning(Func<int, Subject, bool> wasAsked)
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
