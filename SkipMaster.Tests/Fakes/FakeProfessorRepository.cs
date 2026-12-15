using SkipMaster.Professor.Adapter.Out.Repository;
using SkipMaster.Professor.Model;

namespace SkipMaster.Tests.Fakes;

internal sealed class FakeProfessorRepository : IProfessorRepository
{
    public Dictionary<(int SessionId, Subject Subject), TeacherRule> Rules { get; } = [];

    public Task<TeacherRule?> FindRuleAsync(
        int sessionId,
        Subject subject,
        CancellationToken cancellationToken)
    {
        Rules.TryGetValue((sessionId, subject), out TeacherRule? rule);
        return Task.FromResult(rule);
    }

    public Task SaveRuleAsync(
        int sessionId,
        Subject subject,
        TeacherRule rule,
        CancellationToken cancellationToken)
    {
        Rules[(sessionId, subject)] = rule;
        return Task.CompletedTask;
    }

    public Dictionary<(int SessionId, int Day, Subject Subject), TeacherAnswer> Answers { get; } = [];

    public List<TeacherAnswer> Enqueued { get; } = [];

    public Task<TeacherAnswer?> FindAnswerAsync(
        int sessionId,
        int day,
        Subject subject,
        CancellationToken cancellationToken)
    {
        Answers.TryGetValue((sessionId, day, subject), out TeacherAnswer? answer);
        return Task.FromResult(answer);
    }

    public Task SaveAnswerAndEnqueueAsync(
        TeacherAnswer answer,
        CancellationToken cancellationToken)
    {
        Answers[(answer.SessionId, answer.Day, answer.Subject)] = answer;
        Enqueued.Add(answer);
        return Task.CompletedTask;
    }
}
