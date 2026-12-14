namespace SkipMaster.Professor.Contracts;

public sealed record AskTeacherRequest(
    int SessionId,
    int Day,
    Subject Subject,
    bool Attends);

public sealed record AskTeacherResponse(bool Asked);

public sealed record HistoryEntryResponse(
    int SessionId,
    int Day,
    Subject Subject,
    bool Asked);
