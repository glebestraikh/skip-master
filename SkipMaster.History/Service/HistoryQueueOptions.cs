namespace SkipMaster.History.Service;

public sealed class HistoryQueueOptions
{
    public int BatchSize { get; set; } = 50;

    public TimeSpan PollInterval { get; set; } = TimeSpan.FromMilliseconds(100);
}
