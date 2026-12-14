namespace SkipMaster.Professor.Adapter.Out.Http;

public interface IHistoryClient
{
    Task<bool> WasAskedAsync(
        int sessionId,
        int day,
        Subject subject,
        TimeSpan timeout,
        CancellationToken cancellationToken);
}
