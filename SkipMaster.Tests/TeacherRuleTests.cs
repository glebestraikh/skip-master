using SkipMaster.Professor.Model;

namespace SkipMaster.Tests;

[Trait("Category", "Core")]
public sealed class TeacherRuleTests
{
    [Fact]
    public void CoinFlipUsesSequence()
    {
        TeacherRule teacher = new(QuestionRule.CoinFlip, Subject.Calculus, Subject.LinearAlgebra);
        FixedSequenceRandom random = new(0, 1, 0);
        bool[] yesterday = new bool[TeacherRuleFactory.SubjectCount];

        bool[] results =
        [
            teacher.ShouldAsk(yesterday, random),
            teacher.ShouldAsk(yesterday, random),
            teacher.ShouldAsk(yesterday, random),
        ];

        Assert.Equal([false, true, false], results);
        random.AssertExhausted();
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void CopyYesterdayUsesFirstSubject(bool first, bool second)
    {
        TeacherRule teacher = new(QuestionRule.CopyYesterday, Subject.LinearAlgebra, Subject.Calculus);
        FixedSequenceRandom random = new();

        bool[] yesterday = new bool[TeacherRuleFactory.SubjectCount];
        yesterday[(int)Subject.LinearAlgebra] = first;
        yesterday[(int)Subject.Calculus] = second;
        bool result = teacher.ShouldAsk(yesterday, random);

        Assert.Equal(first, result);
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, true, true)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    public void ExactlyOneRequiresDifferentAnswers(
        bool first,
        bool second,
        bool expected)
    {
        TeacherRule rule = new(
            QuestionRule.ExactlyOneYesterday,
            Subject.Calculus,
            Subject.Physics);

        bool[] yesterday = new bool[TeacherRuleFactory.SubjectCount];
        yesterday[(int)Subject.Calculus] = first;
        yesterday[(int)Subject.Physics] = second;

        Assert.Equal(expected, rule.ShouldAsk(yesterday, new FixedSequenceRandom()));
    }
}
