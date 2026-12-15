using SkipMaster.Professor.Adapter.Out.Http;
using SkipMaster.Professor.Exceptions;

namespace SkipMaster.Tests.Fakes;

internal sealed class FakeHistoryClient : IHistoryClient
{
    public Dictionary<(int Day, Subject Subject), bool> Answers { get; } = [];

    public List<(int Day, Subject Subject)> Requests { get; } = [];

    public Task<bool> WasAskedAsync(
        int sessionId,
        int day,
        Subject subject,
        TimeSpan timeout,
        CancellationToken cancellationToken)
    {
        Requests.Add((day, subject));

        if (!Answers.TryGetValue((day, subject), out bool asked))
        {
            throw new HistoryEntryNotFoundException(sessionId, day, subject);
        }

        return Task.FromResult(asked);
    }
}
