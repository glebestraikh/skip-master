using SkipMaster.Student.Model;
using SkipMaster.Student.Ports;
using SkipMaster.Student.Service;

namespace SkipMaster.Student.Adapter.In;

internal sealed class StudentConsole(
    ISemesterRepository repository,
    SemesterService semester,
    ISkipStrategy strategy)
{
    public async Task<StudentRunResult?> RunSemesterAsync(StudentOptions options, CancellationToken token)
    {
        SemesterSession? session = options.Mode == RunMode.Continue
            ? await repository.FindUnfinishedAsync(token)
            : await semester.StartNewAsync(options.Seed ?? Random.Shared.Next(), options.TeacherUrls, token);

        if (session is null)
        {
            return null;
        }

        Console.WriteLine(
            $"Сессия {session.Id}, сид {session.Seed}. День {session.LastDay}, удовольствие {session.Pleasure}.");

        using PeriodicTimer? timer = options.Mode == RunMode.Continuous
            ? new PeriodicTimer(TimeSpan.FromSeconds(5))
            : null;

        StudentRunResult result = await semester.RunAsync(
            session.Id, strategy, options.TeacherUrls, options.Days, PrintDay, token, timer);

        double average = result.EndDay == 0 ? 0 : (double)result.Pleasure / result.EndDay;
        Console.WriteLine(
            $"Итог: удовольствие {result.Pleasure}, среднее в день {average:F2}, дней {result.EndDay}.");
        return result;
    }

    public async Task PrintSessionsAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<SemesterSession> sessions = await repository.ListAsync(
            limit: 20,
            cancellationToken);

        if (sessions.Count == 0)
        {
            Console.WriteLine("Сохранённых сессий нет.");
            return;
        }

        foreach (SemesterSession session in sessions)
        {
            string status = session.IsExpelled
                ? "отчислен"
                : session.IsFinished ? "завершён" : "в процессе";

            Console.WriteLine(
                $"Сессия {session.Id}: день {session.LastDay}/{SemesterInfo.Days}, " +
                $"удовольствие {session.Pleasure}, {status}.");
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
