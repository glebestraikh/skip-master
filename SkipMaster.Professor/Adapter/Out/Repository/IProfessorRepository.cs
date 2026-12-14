using SkipMaster.Professor.Model;

namespace SkipMaster.Professor.Adapter.Out.Repository;

public interface IProfessorRepository
{
    Task<TeacherRule?> FindRuleAsync(int sessionId, Subject subject, CancellationToken cancellationToken);
    Task SaveRuleAsync(int sessionId, Subject subject, TeacherRule rule, CancellationToken cancellationToken);
    Task<TeacherAnswer?> FindAnswerAsync(int sessionId, int day, Subject subject, CancellationToken cancellationToken);
    Task SaveAnswerAndEnqueueAsync(TeacherAnswer answer, CancellationToken cancellationToken);
}
