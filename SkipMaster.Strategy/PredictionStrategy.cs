public sealed class PredictionStrategy : ISkipStrategy
{
    private const int SubjectCount = 6;
    private const int LearningDays = 15;

    private readonly List<(int First, int? Second)>[] _rules =
        new List<(int First, int? Second)>[SubjectCount];

    private readonly bool[] _yesterday = new bool[SubjectCount];

    public string Name => "first version";

    public bool[] DecideDay(int day, IReadOnlyStudentHistory history)
    {
        if (day == 1)
        {
            Array.Clear(_yesterday);

            for (int subject = 0; subject < SubjectCount; subject++)
                _rules[subject] = CreateRules();
        }
        else
        {
            Learn(day - 1, history);
        }

        bool[] attend = new bool[SubjectCount];

        for (int subject = 0; subject < SubjectCount; subject++)
        {
            attend[subject] =
                day <= LearningDays ||
                _rules[subject].Count == 0 ||
                _rules[subject].Any(rule => Predict(rule));
        }

        return attend;
    }

    private void Learn(int day, IReadOnlyStudentHistory history)
    {
        bool[] observed = new bool[SubjectCount];

        for (int subject = 0; subject < SubjectCount; subject++)
        {
            observed[subject] =
                history.WasAsked(day, (Subject)subject) ?? false;

            _rules[subject].RemoveAll(
                rule => Predict(rule) != observed[subject]);
        }

        observed.CopyTo(_yesterday, 0);
    }

    private bool Predict((int First, int? Second) rule)
    {
        if (rule.Second is int second)
            return _yesterday[rule.First] != _yesterday[second];

        return _yesterday[rule.First];
    }

    private static List<(int First, int? Second)> CreateRules()
    {
        List<(int First, int? Second)> rules = [];

        for (int first = 0; first < SubjectCount; first++)
        {
            rules.Add((first, null));

            for (int second = first + 1; second < SubjectCount; second++)
                rules.Add((first, second));
        }

        return rules;
    }
}
