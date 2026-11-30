internal enum QuestionRule
{
    CoinFlip,
    CopyYesterday,
    ExactlyOneYesterday
}

internal readonly record struct Teacher(QuestionRule Rule, int First, int Second)
{
    public static Teacher Create(Random random)
    {
        QuestionRule rule = (QuestionRule)random.Next(3);
        int first = random.Next(Semester.SubjectCount);
        int second = (first + random.Next(1, Semester.SubjectCount)) % Semester.SubjectCount;
        return new Teacher(rule, first, second);
    }

    public bool Asks(bool[] yesterday, Random random) => Rule switch
    {
        QuestionRule.CoinFlip => random.Next(2) == 1,
        QuestionRule.CopyYesterday => yesterday[First],
        QuestionRule.ExactlyOneYesterday => yesterday[First] != yesterday[Second],
        _ => throw new InvalidOperationException()
    };
}
