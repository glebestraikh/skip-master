namespace SkipMaster.Professor.Model;

public sealed record TeacherRule
{
    public TeacherRule(QuestionRule rule, Subject firstSubject, Subject secondSubject)
    {
        if (!Enum.IsDefined(rule))
        {
            throw new ArgumentOutOfRangeException(nameof(rule), rule, "Неизвестное правило.");
        }

        if (!Enum.IsDefined(firstSubject))
        {
            throw new ArgumentOutOfRangeException(nameof(firstSubject), firstSubject, "Неизвестный предмет.");
        }

        if (!Enum.IsDefined(secondSubject))
        {
            throw new ArgumentOutOfRangeException(nameof(secondSubject), secondSubject, "Неизвестный предмет.");
        }

        if (firstSubject == secondSubject)
        {
            throw new ArgumentException("Предметы A и B не могут совпадать.", nameof(secondSubject));
        }

        Rule = rule;
        FirstSubject = firstSubject;
        SecondSubject = secondSubject;
    }

    public int Seed { get; init; }

    public QuestionRule Rule { get; }

    public Subject FirstSubject { get; }

    public Subject SecondSubject { get; }

    public bool Evaluate(IReadOnlyList<bool> yesterdayAsked, Func<bool> coinFlip)
    {
        ArgumentNullException.ThrowIfNull(yesterdayAsked);
        ArgumentNullException.ThrowIfNull(coinFlip);

        if (Rule == QuestionRule.CoinFlip)
        {
            return coinFlip();
        }

        int requiredCount = Rule == QuestionRule.CopyYesterday
            ? (int)FirstSubject + 1
            : Math.Max((int)FirstSubject, (int)SecondSubject) + 1;

        if (yesterdayAsked.Count < requiredCount)
        {
            throw new ArgumentException(
                $"Нужна история хотя бы по {requiredCount} предметам.",
                nameof(yesterdayAsked));
        }

        return Rule switch
        {
            QuestionRule.CopyYesterday => yesterdayAsked[(int)FirstSubject],
            QuestionRule.ExactlyOneYesterday =>
                yesterdayAsked[(int)FirstSubject] != yesterdayAsked[(int)SecondSubject],
            _ => throw new InvalidOperationException($"Неизвестное правило: {Rule}."),
        };
    }

    public bool Evaluate(IReadOnlyList<bool> yesterdayAsked, Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        return Evaluate(yesterdayAsked, () => random.Next(2) == 1);
    }
}
