using SkipMaster.History.Model;

namespace SkipMaster.History.Ports;

public interface IQuestionQueue
{
    Task<IReadOnlyList<QueueMessage>> ReadPendingAsync(
        int batchSize,
        CancellationToken cancellationToken);

    Task MarkProcessedAsync(long messageId, CancellationToken cancellationToken);
}
