namespace SkipMaster.History.Model;

public sealed record HistoryEntry(
    int SessionId,
    int Day,
    Subject Subject,
    bool Asked,
    DateTime RecordedAtUtc);

public sealed record QueueMessage(
    long Id,
    int SessionId,
    int Day,
    Subject Subject,
    bool Asked,
    DateTime EnqueuedAtUtc,
    DateTime? ProcessedAtUtc);
