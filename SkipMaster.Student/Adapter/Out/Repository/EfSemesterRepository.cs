using Microsoft.EntityFrameworkCore;
using SkipMaster.Student.Adapter.Out.Repository.Entities;
using SkipMaster.Student.Exceptions;
using SkipMaster.Student.Model;
using SkipMaster.Student.Ports;

namespace SkipMaster.Student.Adapter.Out.Repository;

public sealed class EfSemesterRepository(StudentDbContext db, TimeProvider clock)
    : ISemesterRepository
{
    public async Task<SemesterSession?> FindAsync(
        int sessionId,
        CancellationToken cancellationToken)
    {
        SemesterSessionEntity? entity = await db.SemesterSessions
            .AsNoTracking()
            .FirstOrDefaultAsync(session => session.Id == sessionId, cancellationToken);

        return entity is null ? null : Map(entity);
    }

    public async Task<SemesterSession?> FindUnfinishedAsync(CancellationToken cancellationToken)
    {
        SemesterSessionEntity? entity = await db.SemesterSessions
            .AsNoTracking()
            .Where(session => !session.IsExpelled && session.LastDay < SemesterInfo.Days)
            .OrderByDescending(session => session.Id)
            .FirstOrDefaultAsync(cancellationToken);

        return entity is null ? null : Map(entity);
    }

    public async Task<IReadOnlyList<SemesterSession>> ListUnfinishedAsync(
        CancellationToken cancellationToken)
    {
        List<SemesterSessionEntity> entities = await db.SemesterSessions
            .AsNoTracking()
            .Where(session => !session.IsExpelled && session.LastDay < SemesterInfo.Days)
            .OrderByDescending(session => session.Id)
            .ToListAsync(cancellationToken);

        return entities.Select(Map).ToArray();
    }

    public async Task<int> CreateAsync(
        int seed,
        CancellationToken cancellationToken)
    {
        DateTime now = clock.GetUtcNow().UtcDateTime;
        SemesterSessionEntity session = new()
        {
            Seed = seed,
            LastDay = 0,
            Pleasure = 0,
            IsExpelled = false,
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
        List<SemesterDayEntity> days = await db.SemesterDays
            .AsNoTracking()
            .Where(day => day.SessionId == sessionId)
            .Include(day => day.Subjects)
            .OrderBy(day => day.Day)
            .ToListAsync(cancellationToken);

        StudentHistory history = new();

        foreach (SemesterDayEntity day in days)
        {
            while (history.DayCount < day.Day)
            {
                history.StartDay();
            }

            foreach (DaySubjectEntity subject in day.Subjects.Where(item => item.Attended))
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

        SemesterSessionEntity session = await db.SemesterSessions.FindAsync([sessionId], cancellationToken)
            ?? throw new SessionNotFoundException(sessionId);

        if (result.Day <= session.LastDay || session.IsExpelled)
        {
            return;
        }

        session.LastDay = result.Day;
        session.Pleasure = result.Pleasure;
        session.IsExpelled = result.IsExpelled;
        session.UpdatedAtUtc = clock.GetUtcNow().UtcDateTime;

        SemesterDayEntity day = new()
        {
            SessionId = sessionId,
            Day = result.Day,
            Pleasure = result.Pleasure,
            IsExpelled = result.IsExpelled,
            CompletedAtUtc = session.UpdatedAtUtc,
        };

        foreach (SubjectOutcome outcome in result.Outcomes)
        {
            day.Subjects.Add(new DaySubjectEntity
            {
                Subject = outcome.Subject,
                Attended = outcome.Attended,
                Asked = outcome.Asked,
            });
        }

        db.SemesterDays.Add(day);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static SemesterSession Map(SemesterSessionEntity entity) => new()
    {
        Id = entity.Id,
        Seed = entity.Seed,
        LastDay = entity.LastDay,
        Pleasure = entity.Pleasure,
        IsExpelled = entity.IsExpelled,
        CreatedAtUtc = entity.CreatedAtUtc,
        UpdatedAtUtc = entity.UpdatedAtUtc,
    };
}
