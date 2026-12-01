public sealed class PredictionStrategy : ISkipStrategy
{
    private const int SubjectCount = 6;
    private const int SemesterDays = 100;
    private static readonly (int First, int? Second, double Weight)[] s_rules = CreateRules();
    private readonly bool[,] _excluded = new bool[SubjectCount, s_rules.Length];
    private readonly bool[] _yesterday = new bool[SubjectCount];
    private readonly bool[] _everAsked = new bool[SubjectCount];
    private int _successfulSkips;

    public string Name => "Прогноз по совместимым правилам";

    public bool[] DecideDay(int day, IReadOnlyStudentHistory history)
    {
        if (day == 1)
        {
            _successfulSkips = 0;
            Array.Clear(_everAsked);
            Array.Clear(_excluded);
            Array.Clear(_yesterday);
        }
        else
        {
            LearnFromYesterday(day - 1, history);
        }

        // У случайного правила вероятность конкретной истории из n ответов равна 2^(-n).
        // Начальные веса трёх типов одинаковы, общий множитель 1/3 сокращается.
        double randomWeight = Math.Pow(0.5, Math.Min(day - 1, 1000));
        var risks = new double[SubjectCount];
        var dailySkips = new double[SubjectCount];
        double totalDailySkips = 0;
        for (int subject = 0; subject < SubjectCount; subject++)
        {
            var (questionRisk, deterministicProbability) = Forecast(subject, randomWeight);
            risks[subject] = questionRisk;

            // Эвристика для будущих дней. При переменных ответах ожидаем около половины
            // пар без вопроса. Если вопросов ещё не было, допускаем и постоянное молчание.
            double quietFraction = _everAsked[subject] ? 0.5 : 0.75;
            dailySkips[subject] = deterministicProbability * quietFraction;
            totalDailySkips += dailySkips[subject];
        }

        bool[] attend = new bool[SubjectCount];
        for (int subject = 0; subject < SubjectCount; subject++)
        {
            // Неожиданный вопрос на почти безопасной паре выдаст случайного преподавателя.
            // При посещении можно сохранить пирожки и дальше прогуливать другие предметы.
            double otherDailySkips = totalDailySkips - dailySkips[subject];
            int horizon = Math.Max(SemesterDays, day);
            double pointsAtStake = horizon + _successfulSkips + (horizon - day) * otherDailySkips;
            double expectedGain = 1 - risks[subject];
            attend[subject] = risks[subject] * pointsAtStake >= expectedGain;
        }

        return attend;
    }

    private (double QuestionRisk, double DeterministicProbability) Forecast(int subject, double randomWeight)
    {
        double totalWeight = randomWeight;
        double askedWeight = randomWeight / 2;
        for (int rule = 0; rule < s_rules.Length; rule++)
        {
            if (_excluded[subject, rule])
            {
                continue;
            }

            totalWeight += s_rules[rule].Weight;
            if (Predict(rule))
            {
                askedWeight += s_rules[rule].Weight;
            }
        }

        return (askedWeight / totalWeight, 1 - randomWeight / totalWeight);
    }

    private void LearnFromYesterday(int day, IReadOnlyStudentHistory history)
    {
        bool[] observed = new bool[SubjectCount];
        for (int subject = 0; subject < SubjectCount; subject++)
        {
            // Раз наступил следующий день, на пропущенной паре точно не спросили.
            observed[subject] = history.WasAsked(day, (Subject)subject) ?? false;
            _everAsked[subject] |= observed[subject];
            if (!history.Attended(day, (Subject)subject))
            {
                _successfulSkips++;
            }

            for (int rule = 0; rule < s_rules.Length; rule++)
            {
                if (Predict(rule) != observed[subject])
                {
                    _excluded[subject, rule] = true;
                }
            }
        }

        observed.CopyTo(_yesterday, 0);
    }

    private bool Predict(int rule)
    {
        var (first, second, _) = s_rules[rule];
        return second is int other ? _yesterday[first] != _yesterday[other] : _yesterday[first];
    }

    private static (int First, int? Second, double Weight)[] CreateRules()
    {
        List<(int First, int? Second, double Weight)> rules = [];
        for (int first = 0; first < SubjectCount; first++)
        {
            rules.Add((first, null, 1.0 / SubjectCount));
            for (int second = first + 1; second < SubjectCount; second++)
            {
                // Для «ровно одного из двух» порядок пары не важен. Всего таких пар 15.
                rules.Add((first, second, 1.0 / 15));
            }
        }

        return rules.ToArray();
    }
}
