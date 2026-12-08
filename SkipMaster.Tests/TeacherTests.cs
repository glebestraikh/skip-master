namespace SkipMaster.Tests;

public sealed class TeacherTests
{
    [Fact]
    public void CoinFlipFollowsTheGivenSequence()
    {
        // Given
        Teacher teacher = new(QuestionRule.CoinFlip, 0, 1);
        FixedSequenceRandom random = new(0, 1, 0);
        bool[] yesterday = new bool[Semester.SubjectCount];

        // When
        bool[] results = [teacher.Asks(yesterday, random), teacher.Asks(yesterday, random), teacher.Asks(yesterday, random)];

        // Then
        Assert.Equal([false, true, false], results);
        random.AssertExhausted();
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void CopyYesterdayUsesOnlyTheFirstSubject(bool first, bool second)
    {
        // Given
        Teacher teacher = new(QuestionRule.CopyYesterday, 0, 1);
        FixedSequenceRandom random = new();

        // When
        bool result = teacher.Asks([first, second], random);

        // Then
        Assert.Equal(first, result);
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, true, true)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    public void ExactlyOneYesterdayUsesBothSubjects(bool first, bool second, bool expected)
    {
        // Given
        Teacher teacher = new(QuestionRule.ExactlyOneYesterday, 0, 1);
        FixedSequenceRandom random = new();

        // When
        bool result = teacher.Asks([first, second], random);

        // Then
        Assert.Equal(expected, result);
    }
}
