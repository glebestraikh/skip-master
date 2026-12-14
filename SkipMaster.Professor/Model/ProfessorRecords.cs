namespace SkipMaster.Professor.Model;

public sealed record TeacherAnswer(
    int SessionId,
    int Day,
    Subject Subject,
    bool Attended,
    bool Asked,
    DateTime CreatedAtUtc);

public sealed record SessionRule(
    int SessionId,
    Subject Subject,
    QuestionRule Rule,
    Subject FirstSubject,
    Subject SecondSubject);

public sealed record QueuedAnswer(
    int SessionId,
    int Day,
    Subject Subject,
    bool Asked,
    DateTime EnqueuedAtUtc)
{
    public long Id { get; init; }

    public DateTime? ProcessedAtUtc { get; init; }
}
