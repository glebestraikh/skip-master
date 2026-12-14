namespace SkipMaster.History.Exceptions;

public sealed class HistoryEntryNotFoundException(int sessionId, int day, Subject subject)
    : Exception($"В истории нет записи за день {day} по предмету {subject} (сессия {sessionId}).")
{
    public int SessionId { get; } = sessionId;

    public int Day { get; } = day;

    public Subject Subject { get; } = subject;
}
