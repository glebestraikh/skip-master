namespace SkipMaster.Student.Model;

public sealed record DayResult(
    int Day,
    int Pleasure,
    bool IsExpelled,
    IReadOnlyList<SubjectOutcome> Outcomes);

public sealed record SubjectOutcome(Subject Subject, bool Attended, bool Asked);

public sealed record StudentRunResult(
    int StartDay,
    int EndDay,
    int Pleasure,
    bool IsExpelled);

public sealed record SemesterDay(
    int SessionId,
    int Day,
    int Pleasure,
    bool IsExpelled,
    DateTime CompletedAtUtc)
{
    public List<LessonResult> Subjects { get; } = [];
}

public sealed record LessonResult(
    int SessionId,
    int Day,
    Subject Subject,
    bool Attended,
    bool Asked);
