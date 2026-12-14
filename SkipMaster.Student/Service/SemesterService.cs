using SkipMaster.Student.Contracts;
using SkipMaster.Student.Exceptions;
using SkipMaster.Student.Model;
using SkipMaster.Student.Ports;

namespace SkipMaster.Student.Service;

public sealed class SemesterService(
    ISemesterRepository repository,
    ITeacherClient teacherClient)
{
    public async Task<SemesterSession> StartNewAsync(
        int seed,
        IReadOnlyList<string> teacherUrls,
        CancellationToken cancellationToken)
    {
        ValidateTeacherUrls(teacherUrls);

        int sessionId = await repository.CreateAsync(seed, cancellationToken);

        foreach (string url in teacherUrls)
        {
            await teacherClient.InitializeSessionAsync(
                url,
                sessionId,
                seed,
                cancellationToken);
        }

        return await repository.FindAsync(sessionId, cancellationToken)
            ?? throw new SessionNotFoundException(sessionId);
    }

    public async Task<StudentRunResult> RunAsync(
        int sessionId,
        ISkipStrategy strategy,
        IReadOnlyList<string> teacherUrls,
        Action<DayResult>? onDayCompleted,
        CancellationToken cancellationToken,
        PeriodicTimer? timer = null)
    {
        ArgumentNullException.ThrowIfNull(strategy);
        ValidateTeacherUrls(teacherUrls);

        SemesterSession session = await repository.FindAsync(sessionId, cancellationToken)
            ?? throw new SessionNotFoundException(sessionId);

        if (session.IsFinished)
        {
            return new StudentRunResult(session.LastDay, session.LastDay, session.Pleasure, session.IsExpelled);
        }

        StudentHistory history = await repository.LoadHistoryAsync(sessionId, cancellationToken);
        history.Replay(strategy);

        int startDay = session.LastDay;
        while (!session.IsFinished)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (timer is not null && !await timer.WaitForNextTickAsync(cancellationToken))
            {
                break;
            }

            DayResult result = await RunDayAsync(session, strategy, history, teacherUrls, cancellationToken);
            await repository.SaveDayAsync(session.Id, result, cancellationToken);

            session.LastDay = result.Day;
            session.Pleasure = result.Pleasure;
            session.IsExpelled = result.IsExpelled;
            onDayCompleted?.Invoke(result);
        }

        return new StudentRunResult(startDay, session.LastDay, session.Pleasure, session.IsExpelled);
    }

    private async Task<DayResult> RunDayAsync(
        SemesterSession session,
        ISkipStrategy strategy,
        StudentHistory history,
        IReadOnlyList<string> teacherUrls,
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
            AskTeacherRequest request = new(session.Id, day, subject, attends, session.Seed);
            AskTeacherResponse response = await teacherClient.AskAsync(teacherUrls[index], request, cancellationToken);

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

    private static void ValidateTeacherUrls(IReadOnlyList<string> teacherUrls)
    {
        ArgumentNullException.ThrowIfNull(teacherUrls);

        if (teacherUrls.Count != SubjectInfo.Count)
        {
            throw new ArgumentException(
                $"Нужно указать {SubjectInfo.Count} адресов преподавателей.",
                nameof(teacherUrls));
        }

        if (teacherUrls.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException("Адреса преподавателей не могут быть пустыми.", nameof(teacherUrls));
        }
    }
}

public sealed record StudentRunResult(
    int StartDay,
    int EndDay,
    int Pleasure,
    bool IsExpelled);
