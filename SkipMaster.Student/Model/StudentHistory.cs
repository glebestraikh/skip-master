namespace SkipMaster.Student.Model;

public sealed class StudentHistory : IReadOnlyStudentHistory
{
    private readonly List<DayObservation[]> _days = [];

    public int DayCount => _days.Count;

    public void StartDay() => _days.Add(new DayObservation[SubjectInfo.Count]);

    public void RecordAttendance(int day, int subject, bool asked) =>
        Record(day, subject, attended: true, asked);

    public void Record(int day, int subject, bool attended, bool asked)
    {
        if (subject < 0 || subject >= SubjectInfo.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(subject), subject, "Неизвестный предмет.");
        }

        if (day < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, "День должен быть положительным.");
        }

        while (_days.Count < day)
        {
            _days.Add(new DayObservation[SubjectInfo.Count]);
        }

        _days[day - 1][subject] = new DayObservation(attended, asked, Processed: true);
    }

    public bool Attended(int day, Subject subject)
    {
        if (IsOutOfRange(day, subject))
        {
            return false;
        }

        DayObservation observation = _days[day - 1][(int)subject];
        return observation.Processed && observation.Attended;
    }

    public bool? WasAsked(int day, Subject subject)
    {
        if (IsOutOfRange(day, subject))
        {
            return null;
        }

        DayObservation observation = _days[day - 1][(int)subject];
        return observation.Processed && observation.Attended ? observation.Asked : null;
    }

    public bool WasAskedActually(int day, Subject subject)
    {
        if (IsOutOfRange(day, subject))
        {
            return false;
        }

        DayObservation observation = _days[day - 1][(int)subject];
        return observation.Processed && observation.Asked;
    }

    private bool IsOutOfRange(int day, Subject subject) =>
        day < 1 || day > _days.Count || (int)subject < 0 || (int)subject >= SubjectInfo.Count;

    public DayObservation[] GetDay(int day)
    {
        if (day < 1 || day > _days.Count)
        {
            return [];
        }

        return _days[day - 1];
    }

    internal void Replay(ISkipStrategy strategy)
    {
        StudentHistory past = new();
        for (int day = 1; day <= DayCount; day++)
        {
            strategy.DecideDay(day, past);
            past._days.Add(_days[day - 1]);
        }
    }
}

public readonly record struct DayObservation(bool Attended, bool Asked, bool Processed);
