internal sealed class Semester
{
    public const int Days = 100;
    public const int SubjectCount = 6;
    private readonly Random _random;
    private readonly ISkipStrategy _strategy;
    private readonly StudentHistory _history;
    private readonly Teacher[] _teachers = new Teacher[SubjectCount];
    private bool[] _yesterday = new bool[SubjectCount];
    private bool[] _today = new bool[SubjectCount];

    public Semester(Random random, ISkipStrategy strategy, StudentHistory history)
    {
        _random = random;
        _strategy = strategy;
        _history = history;
        for (int subject = 0; subject < SubjectCount; subject++)
        {
            _teachers[subject] = Teacher.Create(random);
        }
    }

    public int Day { get; private set; }
    public int Pleasure { get; private set; }
    public bool IsExpelled { get; private set; }

    public static int Run(int seed, ISkipStrategy strategy)
    {
        Semester semester = new(new Random(seed), strategy, new StudentHistory());
        while (semester.Day < Days && !semester.IsExpelled)
        {
            semester.NextDay();
        }

        return semester.Pleasure;
    }

    public void NextDay()
    {
        if (IsExpelled)
        {
            throw new InvalidOperationException("Студент уже отчислен.");
        }

        Day++;
        bool[] attend = _strategy.DecideDay(Day, _history);
        _history.StartDay();
        Pleasure++;
        for (int subject = 0; subject < SubjectCount; subject++)
        {
            _today[subject] = _teachers[subject].Asks(_yesterday, _random);
            if (attend[subject])
            {
                _history.RecordAttendance(Day, subject, _today[subject]);
            }
            else if (_today[subject])
            {
                Pleasure = 0;
                IsExpelled = true;
                return;
            }
            else
            {
                Pleasure++;
            }
        }

        (_yesterday, _today) = (_today, _yesterday);
    }
}
