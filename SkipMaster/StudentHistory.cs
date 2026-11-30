internal sealed class StudentHistory : IReadOnlyStudentHistory
{
    private readonly bool?[,] _answers = new bool?[Semester.Days + 1, Semester.SubjectCount];

    public bool Attended(int day, Subject subject) => WasAsked(day, subject).HasValue;

    public bool? WasAsked(int day, Subject subject) =>
        day >= 1 && day <= Semester.Days ? _answers[day, (int)subject] : null;

    public void RecordAttendance(int day, int subject, bool asked)
    {
        _answers[day, subject] = asked;
    }
}
