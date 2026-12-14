using SkipMaster.Professor.Model;

namespace SkipMaster.Professor.Ports;

public interface ITeacherResultStore
{
    Task<TeacherAnswer?> FindAnswerAsync(
        int sessionId,
        int day,
        Subject subject,
        CancellationToken cancellationToken);

    Task SaveAnswerAndEnqueueAsync(TeacherAnswer answer, CancellationToken cancellationToken);
}
