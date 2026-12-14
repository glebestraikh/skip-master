namespace SkipMaster.Professor.Model;

public sealed record TeacherAnswer(
    int SessionId,
    int Day,
    Subject Subject,
    bool Attended,
    bool Asked,
    DateTime CreatedAtUtc
);
