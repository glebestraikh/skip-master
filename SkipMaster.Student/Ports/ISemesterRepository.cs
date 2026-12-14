using SkipMaster.Student.Model;

namespace SkipMaster.Student.Ports;

public interface ISemesterRepository
{
    Task<SemesterSession?> FindAsync(int sessionId, CancellationToken cancellationToken);

    Task<SemesterSession?> FindUnfinishedAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<SemesterSession>> ListAsync(int limit, CancellationToken cancellationToken);

    Task<int> CreateAsync(int seed, CancellationToken cancellationToken);

    Task<StudentHistory> LoadHistoryAsync(int sessionId, CancellationToken cancellationToken);

    Task SaveDayAsync(int sessionId, DayResult result, CancellationToken cancellationToken);
}
