using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SkipMaster.History.Service;

namespace SkipMaster.History.Adapter.Out.Queue;

public sealed class HistoryQueueConsumer(
    IServiceScopeFactory scopeFactory,
    IOptions<HistoryQueueOptions> options,
    ILogger<HistoryQueueConsumer> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation(
            "Обработчик очереди истории запущен. Пачка: {BatchSize}, интервал: {PollInterval}.",
            options.Value.BatchSize,
            options.Value.PollInterval);

        while (!stoppingToken.IsCancellationRequested)
        {
            TimeSpan delay = options.Value.PollInterval;
            try
            {
                await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
                HistoryService history = scope.ServiceProvider.GetRequiredService<HistoryService>();
                int processed = await history.ProcessPendingAsync(options.Value.BatchSize, stoppingToken);
                if (processed > 0)
                {
                    continue;
                }
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(exception, "Ошибка при обработке очереди истории.");
                delay = TimeSpan.FromSeconds(1);
            }

            await Task.Delay(delay, stoppingToken);
        }
    }
}
