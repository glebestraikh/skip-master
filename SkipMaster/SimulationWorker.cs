using Microsoft.Extensions.Hosting;

internal sealed class SimulationWorker(Semester semester, IHostApplicationLifetime lifetime) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Console.WriteLine("Новый день каждые 5 секунд.");
        if (!Console.IsInputRedirected)
        {
            Console.WriteLine("Для выхода нажмите любую клавишу.");
        }

        using PeriodicTimer timer = new(TimeSpan.FromSeconds(5));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            semester.NextDay();
            double average = (double)semester.Pleasure / semester.Day;
            Console.WriteLine($"День {semester.Day}. Удовольствие: {semester.Pleasure}. Среднее в день: {average:F2}.");
            if (semester.IsExpelled)
            {
                Console.WriteLine("Студент отчислен.");
                lifetime.StopApplication();
                return;
            }
        }
    }
}
