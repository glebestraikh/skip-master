namespace SkipMaster.Professor.Adapter.Out.Repository.Entities;

public sealed class QueueMessageEntity
{
    public long Id { get; set; }

    public int SessionId { get; set; }

    public int Day { get; set; }

    public Subject Subject { get; set; }

    public bool Asked { get; set; }

    public DateTime EnqueuedAtUtc { get; set; }

    public DateTime? ProcessedAtUtc { get; set; }
}
