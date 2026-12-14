using SkipMaster.History.Exceptions;
using SkipMaster.History.Model;
using SkipMaster.History.Adapter.Out.Repository;

namespace SkipMaster.History.Service;

public sealed class HistoryService(
    HistoryRepository repository,
    QuestionQueue queue,
    TimeProvider clock)
{
    public async Task<HistoryEntry> WaitForEntryAsync(
        int sessionId,
        int day,
        Subject subject,
        TimeSpan timeout,
        CancellationToken cancellationToken)
    {
        DateTime deadline = clock.GetUtcNow().UtcDateTime + timeout;


        while (true)
        {
            HistoryEntry? entry = await repository.FindEntryAsync(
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
        repository.FindDayAsync(sessionId, day, cancellationToken);

    public async Task<int> ProcessQueueAsync(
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

            await repository.SaveEntryAsync(entry, cancellationToken);
            await queue.MarkProcessedAsync(message.Id, cancellationToken);
        }

        return messages.Count;
    }
}
