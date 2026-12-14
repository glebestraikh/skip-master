namespace SkipMaster.Student.Model;

public sealed class StudentHistory : IReadOnlyStudentHistory
{
    private readonly List<bool?[]> _days = [];

    public int DayCount => _days.Count;

    public void StartDay() => _days.Add(new bool?[SubjectInfo.Count]);

    public void RecordAttendance(int day, int subject, bool asked) =>
        _days[day - 1][subject] = asked;

    public bool Attended(int day, Subject subject) => WasAsked(day, subject).HasValue;

    public bool? WasAsked(int day, Subject subject)
    {
        if (day < 1 || day > DayCount || !Enum.IsDefined(subject))
        {
            return null;
        }

        return _days[day - 1][(int)subject];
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
