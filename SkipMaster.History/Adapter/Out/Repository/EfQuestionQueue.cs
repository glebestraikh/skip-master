using Microsoft.EntityFrameworkCore;
using SkipMaster.History.Model;
using SkipMaster.History.Ports;

namespace SkipMaster.History.Adapter.Out.Repository;

public sealed class EfQuestionQueue(QueueDbContext db, TimeProvider clock) : IQuestionQueue
{
    public async Task<IReadOnlyList<QueueMessage>> ReadPendingAsync(
        int batchSize,
        CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(batchSize, 1);

        // При первом запуске преподаватель может ещё создавать очередь.
        bool ready = await db.Database.SqlQueryRaw<bool>(
            "SELECT to_regclass('queue.queue_messages') IS NOT NULL AS \"Value\"").SingleAsync(cancellationToken);
        if (!ready)
        {
            return [];
        }

        return await db.QueueMessages.AsNoTracking()
            .Where(message => message.ProcessedAtUtc == null)
            .OrderBy(message => message.Id)
            .Take(batchSize)
            .ToListAsync(cancellationToken);
    }

    public async Task MarkProcessedAsync(long messageId, CancellationToken cancellationToken)
    {
        DateTime processedAtUtc = clock.GetUtcNow().UtcDateTime;

        await db.QueueMessages
            .Where(message => message.Id == messageId && message.ProcessedAtUtc == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    message => message.ProcessedAtUtc,
                    processedAtUtc),
                cancellationToken);
    }
}
