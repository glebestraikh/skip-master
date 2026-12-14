namespace SkipMaster.Professor.Model;

public sealed record TeacherRule
{
    public TeacherRule(QuestionRule rule, Subject firstSubject, Subject secondSubject)
    {
        if (!Enum.IsDefined(rule))
        {
            throw new ArgumentOutOfRangeException(nameof(rule));
        }

        if (!Enum.IsDefined(firstSubject) || !Enum.IsDefined(secondSubject))
        {
            throw new ArgumentException("Неизвестный предмет.");
        }

        if (firstSubject == secondSubject)
        {
            throw new ArgumentException("Предметы A и B не могут совпадать.", nameof(secondSubject));
        }

        Rule = rule;
        FirstSubject = firstSubject;
        SecondSubject = secondSubject;
    }

    public QuestionRule Rule { get; }

    public Subject FirstSubject { get; }

    public Subject SecondSubject { get; }

    public bool ShouldAsk(IReadOnlyList<bool> yesterday, Random random) => Rule switch
    {
        QuestionRule.CoinFlip => random.Next(2) == 1,
        QuestionRule.CopyYesterday => yesterday[(int)FirstSubject],
        QuestionRule.ExactlyOneYesterday => yesterday[(int)FirstSubject] != yesterday[(int)SecondSubject],
        _ => throw new InvalidOperationException("Неизвестное правило."),
    };
}
