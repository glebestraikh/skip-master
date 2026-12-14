namespace SkipMaster.History.Contracts;

public sealed record HistoryEntryResponse(
    int SessionId,
    int Day,
    Subject Subject,
    bool Asked);
