using Microsoft.Extensions.Hosting;

internal sealed class KeyboardStopService(IHostApplicationLifetime lifetime) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (Console.IsInputRedirected)
        {
            return;
        }

        while (!Console.KeyAvailable)
        {
            await Task.Delay(100, stoppingToken);
        }

        Console.ReadKey(intercept: true);
        lifetime.StopApplication();
    }
}
