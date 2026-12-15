using SkipMaster.Student.Model;

namespace SkipMaster.Student.Adapter.Out.Repository;

public interface IStudentRepository
{
    Task<SemesterSession?> FindAsync(int sessionId, CancellationToken cancellationToken);

    Task<SemesterSession?> FindLatestUnfinishedAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<SemesterSession>> ListUnfinishedAsync(CancellationToken cancellationToken);

    Task<int> CreateAsync(CancellationToken cancellationToken);

    Task<StudentHistory> LoadHistoryAsync(int sessionId, CancellationToken cancellationToken);

    Task SaveDayAsync(int sessionId, DayResult result, CancellationToken cancellationToken);
}
