internal sealed class StudentHistory : IReadOnlyStudentHistory
{
    private readonly List<bool?[]> _days = [];

    public void StartDay() => _days.Add(new bool?[Semester.SubjectCount]);

    public bool Attended(int day, Subject subject) => WasAsked(day, subject).HasValue;

    public bool? WasAsked(int day, Subject subject) =>
        day >= 1 && day <= _days.Count ? _days[day - 1][(int)subject] : null;

    public void RecordAttendance(int day, int subject, bool asked)
    {
        _days[day - 1][subject] = asked;
    }
}
