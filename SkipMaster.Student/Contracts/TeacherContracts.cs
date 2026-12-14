namespace SkipMaster.Student.Contracts;

public sealed record AskTeacherRequest(
    int SessionId,
    int Day,
    Subject Subject,
    bool Attends,
    int? Seed = null);

public sealed record AskTeacherResponse(bool Asked);
