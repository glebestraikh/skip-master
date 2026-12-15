using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SkipMaster.Student.Model;
using SkipMaster.Student.Service;

namespace SkipMaster.Student.Adapter.In;

internal sealed class StudentConsole(
    IServiceScopeFactory scopeFactory,
    IHostApplicationLifetime lifetime,
    StudentOptions options) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        bool continuous = options.Mode == RunMode.Continuous;
        if (continuous)
        {
            Console.WriteLine("Новый день каждые 5 секунд. Для выхода нажмите любую клавишу.");
        }

        try
        {
            do
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                StudentService student = scope.ServiceProvider.GetRequiredService<StudentService>();

                if (options.Mode == RunMode.List)
                {
                    PrintSessions(await student.ListUnfinishedAsync(stoppingToken));
                    return;
                }

                SemesterSession? session = options.Mode == RunMode.Continue
                    ? await student.ResumeSemesterAsync(options.SessionId, stoppingToken)
                    : await student.StartSemesterAsync(stoppingToken);

                if (session is null)
                {
                    Console.Error.WriteLine("Семестр не найден или завершён. Посмотрите --list или начните новый с --new.");
                    Environment.ExitCode = 1;
                    return;
                }

                ISkipStrategy strategy = scope.ServiceProvider.GetRequiredService<ISkipStrategy>();
                StudentRunResult result = await RunSemesterAsync(student, session, strategy, stoppingToken);
                if (result.IsExpelled)
                {
                    return;
                }
            }
            while (continuous && !stoppingToken.IsCancellationRequested);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            Console.WriteLine("Выполнение остановлено.");
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"Ошибка: {exception.Message}");
            Environment.ExitCode = 1;
        }
        finally
        {
            lifetime.StopApplication();
        }
    }

    private async Task<StudentRunResult> RunSemesterAsync(
        StudentService student, SemesterSession session, ISkipStrategy strategy, CancellationToken token)
    {
        Console.WriteLine(
            $"Сессия {session.Id}. День {session.LastDay}, удовольствие {session.Pleasure}.");

        using PeriodicTimer? timer = options.Mode == RunMode.Continuous
            ? new PeriodicTimer(TimeSpan.FromSeconds(5))
            : null;

        StudentRunResult result = await student.RunSemesterAsync(
            session.Id, strategy, PrintDay, token, timer);

        double average = result.EndDay == 0 ? 0 : (double)result.Pleasure / result.EndDay;
        Console.WriteLine(
            $"Итог: удовольствие {result.Pleasure}, среднее в день {average:F2}, дней {result.EndDay}.");
        return result;
    }

    private static void PrintSessions(IReadOnlyList<SemesterSession> sessions)
    {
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
