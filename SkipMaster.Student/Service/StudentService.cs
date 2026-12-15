using SkipMaster.Student.Adapter.Out.Http;
using SkipMaster.Student.Adapter.Out.Repository;
using SkipMaster.Student.Contracts;
using SkipMaster.Student.Exceptions;
using SkipMaster.Student.Model;

namespace SkipMaster.Student.Service;

public sealed class StudentService(
    IStudentRepository repository,
    ITeacherClient teacherClient)
{
    public async Task<SemesterSession> StartSemesterAsync(CancellationToken cancellationToken)
    {
        int sessionId = await repository.CreateAsync(cancellationToken);

        await InitializeTeachersAsync(sessionId, cancellationToken);

        return await repository.FindAsync(sessionId, cancellationToken)
            ?? throw new SessionNotFoundException(sessionId);
    }

    public Task<IReadOnlyList<SemesterSession>> ListUnfinishedAsync(CancellationToken cancellationToken) =>
        repository.ListUnfinishedAsync(cancellationToken);

    public async Task<SemesterSession?> ResumeSemesterAsync(int? sessionId, CancellationToken cancellationToken)
    {
        SemesterSession? session = sessionId is int id
            ? await repository.FindAsync(id, cancellationToken)
            : await repository.FindLatestUnfinishedAsync(cancellationToken);

        if (session is null || session.IsFinished)
        {
            return null;
        }

        if (session.LastDay == 0)
        {
            await InitializeTeachersAsync(session.Id, cancellationToken);
        }

        return session;
    }

    private async Task InitializeTeachersAsync(
        int sessionId,
        CancellationToken cancellationToken)
    {
        foreach (Subject subject in SubjectInfo.All)
        {
            await teacherClient.InitializeSessionAsync(subject, sessionId, cancellationToken);
        }
    }

    public async Task<StudentRunResult> RunSemesterAsync(
        int sessionId,
        ISkipStrategy strategy,
        Action<DayResult>? onDayCompleted,
        CancellationToken cancellationToken,
        PeriodicTimer? timer = null,
        bool continuous = false)
    {
        ArgumentNullException.ThrowIfNull(strategy);

        SemesterSession session = await repository.FindAsync(sessionId, cancellationToken)
            ?? throw new SessionNotFoundException(sessionId);

        if (session.IsExpelled || (!continuous && session.IsFinished))
        {
            return new StudentRunResult(session.LastDay, session.LastDay, session.Pleasure, session.IsExpelled);
        }

        StudentHistory history = await repository.LoadHistoryAsync(sessionId, cancellationToken);
        history.Replay(strategy);

        int startDay = session.LastDay;
        while (!session.IsExpelled && (continuous || !session.IsFinished))
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (timer is not null && !await timer.WaitForNextTickAsync(cancellationToken))
            {
                break;
            }

            DayResult result = await SimulateDayAsync(session, strategy, history, cancellationToken);
            await repository.SaveDayAsync(session.Id, result, cancellationToken);

            session.LastDay = result.Day;
            session.Pleasure = result.Pleasure;
            session.IsExpelled = result.IsExpelled;
            onDayCompleted?.Invoke(result);
        }

        return new StudentRunResult(startDay, session.LastDay, session.Pleasure, session.IsExpelled);
    }

    private async Task<DayResult> SimulateDayAsync(
        SemesterSession session,
        ISkipStrategy strategy,
        StudentHistory history,
        CancellationToken cancellationToken)
    {
        int day = session.LastDay + 1;
        bool[] attendance = strategy.DecideDay(day, history);
        if (attendance is not { Length: SubjectInfo.Count })
        {
            throw new InvalidOperationException(
                $"Стратегия должна вернуть решение по {SubjectInfo.Count} предметам.");
        }

        history.StartDay();
        int pleasure = session.Pleasure + 1;
        List<SubjectOutcome> outcomes = new(SubjectInfo.Count);

        foreach (Subject subject in SubjectInfo.All)
        {
            int index = (int)subject;
            bool attends = attendance[index];
            AskTeacherRequest request = new(session.Id, day, subject, attends);
            AskTeacherResponse response = await teacherClient.AskAsync(request, cancellationToken);

            outcomes.Add(new SubjectOutcome(subject, attends, response.Asked));

            if (attends)
            {
                history.RecordAttendance(day, index, response.Asked);
                continue;
            }

            if (response.Asked)
            {
                return new DayResult(day, 0, IsExpelled: true, outcomes);
            }

            pleasure++;
        }

        return new DayResult(day, pleasure, IsExpelled: false, outcomes);
    }
}
