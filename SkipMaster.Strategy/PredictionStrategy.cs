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

            List<(int First, int? Second)> rules = [];
            for (int first = 0; first < SubjectCount; first++)
            {
                rules.Add((first, null));
                for (int second = first + 1; second < SubjectCount; second++)
                {
                    rules.Add((first, second));
                }
            }

            for (int subject = 0; subject < SubjectCount; subject++)
            {
                _rules[subject] = new(rules);
            }
        }
        else
        {
            bool[] observed = new bool[SubjectCount];
            for (int subject = 0; subject < SubjectCount; subject++)
            {
                bool asked = history.WasAsked(day - 1, (Subject)subject) ?? false;
                observed[subject] = asked;
                _rules[subject].RemoveAll(rule => Predict(rule) != asked);
            }

            observed.CopyTo(_yesterday, 0);
        }

        bool[] attend = new bool[SubjectCount];

        for (int subject = 0; subject < SubjectCount; subject++)
        {
            attend[subject] =
                day <= LearningDays ||
                _rules[subject].Count == 0 ||
                _rules[subject].Any(Predict);
        }

        return attend;
    }

    private bool Predict((int First, int? Second) rule)
    {
        if (rule.Second is int second)
            return _yesterday[rule.First] != _yesterday[second];

        return _yesterday[rule.First];
    }
}
