namespace SkipMaster.Professor.Ports;

public interface IHistoryClient
{
    Task<bool> GetAskedAsync(
        int sessionId,
        int day,
        Subject subject,
        TimeSpan timeout,
        CancellationToken cancellationToken);
}
