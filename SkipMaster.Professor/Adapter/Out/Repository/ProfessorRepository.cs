using Microsoft.EntityFrameworkCore;
using Npgsql;
using SkipMaster.Professor.Exceptions;
using SkipMaster.Professor.Model;

namespace SkipMaster.Professor.Adapter.Out.Repository;

public sealed class ProfessorRepository(ProfessorDbContext db) : IProfessorRepository
{
    public async Task<TeacherRule?> FindRuleAsync(
        int sessionId,
        Subject subject,
        CancellationToken cancellationToken)
    {
        SessionRule? entity = await db.TeacherRules
            .AsNoTracking()
            .FirstOrDefaultAsync(
                rule => rule.SessionId == sessionId && rule.Subject == subject,
                cancellationToken);

        return entity is null
            ? null
            : new TeacherRule(entity.Rule, entity.FirstSubject, entity.SecondSubject);
    }

    public async Task SaveRuleAsync(
        int sessionId,
        Subject subject,
        TeacherRule rule,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rule);

        db.TeacherRules.Add(new SessionRule(
            sessionId, subject, rule.Rule, rule.FirstSubject, rule.SecondSubject));

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            db.ChangeTracker.Clear();
        }
    }

    public Task<TeacherAnswer?> FindAnswerAsync(
        int sessionId, int day, Subject subject, CancellationToken cancellationToken) =>
        db.TeacherAnswers.AsNoTracking().FirstOrDefaultAsync(
            answer => answer.SessionId == sessionId && answer.Day == day && answer.Subject == subject,
            cancellationToken);

    public async Task SaveAnswerAndEnqueueAsync(TeacherAnswer answer, CancellationToken cancellationToken)
    {
        db.TeacherAnswers.Add(answer);
        db.QueueMessages.Add(new QueuedAnswer(
            answer.SessionId, answer.Day, answer.Subject, answer.Asked, answer.CreatedAtUtc));

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            db.ChangeTracker.Clear();
            throw new TeacherAnswerConflictException(answer.SessionId, answer.Day, answer.Subject);
        }
    }
}
