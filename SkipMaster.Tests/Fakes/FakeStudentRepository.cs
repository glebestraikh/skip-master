using SkipMaster.Student.Adapter.Out.Repository;
using SkipMaster.Student.Model;

namespace SkipMaster.Tests.Fakes;

internal sealed class FakeStudentRepository : IStudentRepository
{
    private readonly Dictionary<int, SemesterSession> _sessions = [];
    private readonly Dictionary<int, StudentHistory> _histories = [];
    private int _nextId = 1;

    public List<DayResult> SavedDays { get; } = [];

    public Task<SemesterSession?> FindAsync(
        int sessionId,
        CancellationToken cancellationToken) =>
        Task.FromResult(_sessions.GetValueOrDefault(sessionId));

    public Task<SemesterSession?> FindLatestUnfinishedAsync(CancellationToken cancellationToken) =>
        Task.FromResult(_sessions.Values.Where(session => !session.IsFinished).MaxBy(session => session.Id));

    public Task<IReadOnlyList<SemesterSession>> ListUnfinishedAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<SemesterSession>>(_sessions.Values
            .Where(session => !session.IsFinished)
            .OrderByDescending(session => session.Id)
            .ToArray());

    public Task<int> CreateAsync(CancellationToken cancellationToken)
    {
        int id = _nextId++;
        _sessions[id] = new SemesterSession { Id = id };
        _histories[id] = new StudentHistory();

        return Task.FromResult(id);
    }

    public Task<StudentHistory> LoadHistoryAsync(
        int sessionId,
        CancellationToken cancellationToken) =>
        Task.FromResult(_histories[sessionId]);

    public Task SaveDayAsync(
        int sessionId,
        DayResult result,
        CancellationToken cancellationToken)
    {
        SemesterSession session = _sessions[sessionId];
        session.LastDay = result.Day;
        session.Pleasure = result.Pleasure;
        session.IsExpelled = result.IsExpelled;
        SavedDays.Add(result);

        return Task.CompletedTask;
    }
}
