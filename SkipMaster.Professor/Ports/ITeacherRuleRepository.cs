using SkipMaster.Professor.Model;

namespace SkipMaster.Professor.Ports;

public interface ITeacherRuleRepository
{
    Task<TeacherRule?> FindAsync(
        int sessionId,
        Subject subject,
        CancellationToken cancellationToken);

    Task SaveAsync(
        int sessionId,
        Subject subject,
        TeacherRule rule,
        CancellationToken cancellationToken);
}
