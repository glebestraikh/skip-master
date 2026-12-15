using Microsoft.EntityFrameworkCore;
using SkipMaster.Student.Exceptions;
using SkipMaster.Student.Model;

namespace SkipMaster.Student.Adapter.Out.Repository;

public sealed class StudentRepository(StudentDbContext db, TimeProvider clock)
    : IStudentRepository
{
    private IQueryable<SemesterSession> UnfinishedSessions => db.SemesterSessions
        .AsNoTracking()
        .Where(session => !session.IsExpelled && session.LastDay < SemesterInfo.Days)
        .OrderByDescending(session => session.Id);

    public Task<SemesterSession?> FindAsync(int sessionId, CancellationToken cancellationToken) =>
        db.SemesterSessions.AsNoTracking().FirstOrDefaultAsync(session => session.Id == sessionId, cancellationToken);

    public Task<SemesterSession?> FindLatestUnfinishedAsync(CancellationToken cancellationToken) =>
        UnfinishedSessions.FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<SemesterSession>> ListUnfinishedAsync(CancellationToken cancellationToken) =>
        await UnfinishedSessions.ToListAsync(cancellationToken);

    public async Task<int> CreateAsync(CancellationToken cancellationToken)
    {
        DateTime now = clock.GetUtcNow().UtcDateTime;
        SemesterSession session = new()
        {
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
        };

        db.SemesterSessions.Add(session);
        await db.SaveChangesAsync(cancellationToken);

        return session.Id;
    }

    public async Task<StudentHistory> LoadHistoryAsync(
        int sessionId,
        CancellationToken cancellationToken)
    {
        List<SemesterDay> days = await db.SemesterDays
            .AsNoTracking()
            .Where(day => day.SessionId == sessionId)
            .Include(day => day.Subjects)
            .OrderBy(day => day.Day)
            .ToListAsync(cancellationToken);

        StudentHistory history = new();

        foreach (SemesterDay day in days)
        {
            while (history.DayCount < day.Day)
            {
                history.StartDay();
            }

            foreach (LessonResult subject in day.Subjects.Where(item => item.Attended))
            {
                history.RecordAttendance(day.Day, (int)subject.Subject, subject.Asked);
            }
        }

        return history;
    }

    public async Task SaveDayAsync(
        int sessionId,
        DayResult result,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(result);

        SemesterSession session = await db.SemesterSessions.FindAsync([sessionId], cancellationToken)
            ?? throw new SessionNotFoundException(sessionId);

        if (result.Day <= session.LastDay || session.IsExpelled)
        {
            return;
        }

        session.LastDay = result.Day;
        session.Pleasure = result.Pleasure;
        session.IsExpelled = result.IsExpelled;
        session.UpdatedAtUtc = clock.GetUtcNow().UtcDateTime;

        SemesterDay day = new(
            sessionId, result.Day, result.Pleasure, result.IsExpelled, session.UpdatedAtUtc);

        foreach (SubjectOutcome outcome in result.Outcomes)
        {
            day.Subjects.Add(new LessonResult(
                sessionId, result.Day, outcome.Subject, outcome.Attended, outcome.Asked));
        }

        db.SemesterDays.Add(day);
        await db.SaveChangesAsync(cancellationToken);
    }
}
