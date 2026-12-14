using SkipMaster.History.Model;

namespace SkipMaster.History.Ports;

public interface IHistoryStore
{
    Task<HistoryEntry?> FindAsync(
        int sessionId,
        int day,
        Subject subject,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<HistoryEntry>> FindDayAsync(
        int sessionId,
        int day,
        CancellationToken cancellationToken);

    Task AppendAsync(HistoryEntry entry, CancellationToken cancellationToken);
}
