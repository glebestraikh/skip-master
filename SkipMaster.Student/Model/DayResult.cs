namespace SkipMaster.Student.Model;

public sealed record DayResult(
    int Day,
    int Pleasure,
    bool IsExpelled,
    IReadOnlyList<SubjectOutcome> Outcomes);

public sealed record SubjectOutcome(Subject Subject, bool Attended, bool Asked);
