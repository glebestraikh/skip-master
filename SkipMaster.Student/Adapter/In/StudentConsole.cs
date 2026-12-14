using SkipMaster.Student.Model;
using SkipMaster.Student.Ports;
using SkipMaster.Student.Service;

namespace SkipMaster.Student.Adapter.In;

internal sealed class StudentConsole(
    ISemesterRepository repository,
    SemesterService semester,
    ISkipStrategy strategy)
{
    public async Task<StudentRunResult?> RunSemesterAsync(
        StudentOptions options, IReadOnlyList<string> teacherUrls, CancellationToken token)
    {
        SemesterSession? session;
        if (options.Mode == RunMode.Continue)
        {
            session = options.SessionId is int id
                ? await repository.FindAsync(id, token)
                : await repository.FindUnfinishedAsync(token);

            if (session is null || session.IsFinished)
            {
                return null;
            }
        }
        else
        {
            session = await semester.StartNewAsync(Random.Shared.Next(), teacherUrls, token);
        }

        Console.WriteLine(
            $"Сессия {session.Id}, сид {session.Seed}. День {session.LastDay}, удовольствие {session.Pleasure}.");

        using PeriodicTimer? timer = options.Mode == RunMode.Continuous
            ? new PeriodicTimer(TimeSpan.FromSeconds(5))
            : null;

        StudentRunResult result = await semester.RunAsync(
            session.Id, strategy, teacherUrls, SemesterInfo.Days, PrintDay, token, timer);

        double average = result.EndDay == 0 ? 0 : (double)result.Pleasure / result.EndDay;
        Console.WriteLine(
            $"Итог: удовольствие {result.Pleasure}, среднее в день {average:F2}, дней {result.EndDay}.");
        return result;
    }

    public async Task PrintSessionsAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<SemesterSession> sessions = await repository.ListUnfinishedAsync(cancellationToken);

        if (sessions.Count == 0)
        {
            Console.WriteLine("Незавершённых семестров нет.");
            return;
        }

        foreach (SemesterSession session in sessions)
        {
            Console.WriteLine(
                $"Сессия {session.Id}: день {session.LastDay}/{SemesterInfo.Days}, " +
                $"удовольствие {session.Pleasure}.");
        }
    }

    private static void PrintDay(DayResult result)
    {
        double average = (double)result.Pleasure / result.Day;

        Console.WriteLine(
            $"День {result.Day}: удовольствие {result.Pleasure}, среднее {average:F2}.");

        if (result.IsExpelled)
        {
            Console.WriteLine("Студент отчислен.");
        }
    }
}
