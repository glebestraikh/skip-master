using SkipMaster.Professor.Adapter.Out.Http;
using SkipMaster.Professor.Adapter.Out.Repository;
using SkipMaster.Professor.Contracts;
using SkipMaster.Professor.Exceptions;
using SkipMaster.Professor.Model;

namespace SkipMaster.Professor.Service;

public sealed class ProfessorService(
    ProfessorOptions options,
    IProfessorRepository repository,
    IHistoryClient history,
    Random random,
    TimeProvider clock)
{
    private const int SemesterDays = 100;

    public async Task InitializeSessionAsync(int sessionId, CancellationToken cancellationToken)
    {
        TeacherRule? existing = await repository.FindRuleAsync(sessionId, options.Subject, cancellationToken);
        if (existing is null)
        {
            TeacherRule rule = TeacherRuleFactory.Create(random);
            await repository.SaveRuleAsync(sessionId, options.Subject, rule, cancellationToken);
        }
    }

    public async Task<AskTeacherResponse> AskAsync(
        AskTeacherRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Subject != options.Subject)
        {
            throw new TeacherSubjectMismatchException(options.Subject, request.Subject);
        }

        if (request.Day is < 1 or > SemesterDays)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request),
                request.Day,
                "Некорректный день семестра.");
        }

        TeacherAnswer? existing = await repository.FindAnswerAsync(
            request.SessionId,
            request.Day,
            request.Subject,
            cancellationToken);

        if (existing is not null)
        {
            return new AskTeacherResponse(existing.Asked);
        }

        TeacherRule rule = await repository.FindRuleAsync(request.SessionId, options.Subject, cancellationToken)
            ?? throw new SessionNotFoundException(request.SessionId);
        bool asked = await ShouldAskAsync(rule, request, cancellationToken);

        TeacherAnswer answer = new(
            request.SessionId,
            request.Day,
            request.Subject,
            request.Attends,
            asked,
            clock.GetUtcNow().UtcDateTime);

        await repository.SaveAnswerAndEnqueueAsync(answer, cancellationToken);

        return new AskTeacherResponse(asked);
    }

    private async Task<bool> ShouldAskAsync(
        TeacherRule rule,
        AskTeacherRequest request,
        CancellationToken cancellationToken)
    {
        Task<bool> ReadYesterdayAsync(Subject subject) =>
            history.WasAskedAsync(request.SessionId, request.Day - 1, subject, options.HistoryTimeout, cancellationToken);

        bool[] yesterday = new bool[TeacherRuleFactory.SubjectCount];
        if (request.Day > 1 && rule.Rule != QuestionRule.CoinFlip)
        {
            yesterday[(int)rule.FirstSubject] = await ReadYesterdayAsync(rule.FirstSubject);
            if (rule.Rule == QuestionRule.ExactlyOneYesterday)
            {
                yesterday[(int)rule.SecondSubject] = await ReadYesterdayAsync(rule.SecondSubject);
            }
        }

        return rule.ShouldAsk(yesterday, random);
    }
}
