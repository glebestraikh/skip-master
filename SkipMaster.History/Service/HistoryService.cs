using SkipMaster.History.Exceptions;
using SkipMaster.History.Model;
using SkipMaster.History.Ports;

namespace SkipMaster.History.Service;

public sealed class HistoryService(
    IHistoryStore store,
    IQuestionQueue queue,
    TimeProvider clock)
{
    public async Task<HistoryEntry> GetEntryAsync(
        int sessionId,
        int day,
        Subject subject,
        TimeSpan timeout,
        CancellationToken cancellationToken)
    {
        DateTime deadline = clock.GetUtcNow().UtcDateTime + timeout;

        // Запись из очереди может прийти позже запроса. До таймаута ждём её появления.
        while (true)
        {
            HistoryEntry? entry = await store.FindAsync(
                sessionId,
                day,
                subject,
                cancellationToken);

            if (entry is not null)
            {
                return entry;
            }

            if (clock.GetUtcNow().UtcDateTime >= deadline)
            {
                throw new HistoryEntryNotFoundException(sessionId, day, subject);
            }

            await Task.Delay(TimeSpan.FromMilliseconds(50), cancellationToken);
        }
    }

    public Task<IReadOnlyList<HistoryEntry>> GetDayAsync(
        int sessionId,
        int day,
        CancellationToken cancellationToken) =>
        store.FindDayAsync(sessionId, day, cancellationToken);

    public async Task<int> ProcessPendingAsync(
        int batchSize,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<QueueMessage> messages = await queue.ReadPendingAsync(
            batchSize,
            cancellationToken);

        foreach (QueueMessage message in messages)
        {
            HistoryEntry entry = new(
                message.SessionId,
                message.Day,
                message.Subject,
                message.Asked,
                clock.GetUtcNow().UtcDateTime);

            await store.AppendAsync(entry, cancellationToken);
            await queue.MarkProcessedAsync(message.Id, cancellationToken);
        }

        return messages.Count;
    }
}
