using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SkipMaster.Student.Adapter.In;
using SkipMaster.Student.Adapter.Out.Http;
using SkipMaster.Student.Adapter.Out.Repository;
using SkipMaster.Student.Exceptions;
using SkipMaster.Student.Ports;
using SkipMaster.Student.Service;

StudentOptions options;

try
{
    options = StudentOptions.Parse(args);
}
catch (ArgumentException exception)
{
    Console.Error.WriteLine(exception.Message);
    StudentOptions.PrintUsage();
    return 1;
}

if (options.Mode == RunMode.Help)
{
    StudentOptions.PrintUsage();
    return 0;
}

if (options.Mode == RunMode.Benchmark)
{
    StrategyBenchmark.Run(options.Seed ?? Random.Shared.Next());
    return 0;
}

HostApplicationBuilder builder = Host.CreateApplicationBuilder(
    new HostApplicationBuilderSettings
    {
        Args = [],
        ContentRootPath = AppContext.BaseDirectory,
    });

string connection = builder.Configuration.GetConnectionString("Student")
    ?? throw new InvalidOperationException("Укажите ConnectionStrings__Student.");
string[] teacherUrls = builder.Configuration.GetRequiredSection("TeacherUrls").Get<string[]>()!;
builder.Services.AddDbContext<StudentDbContext>(db => db.UseNpgsql(connection));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ISemesterRepository, EfSemesterRepository>();
builder.Services.AddHttpClient("teacher", client => client.Timeout = TimeSpan.FromSeconds(30));
builder.Services.AddScoped<ITeacherClient, HttpTeacherClient>();
builder.Services.AddHostedService<KeyboardStopService>();
builder.Services.AddScoped<ISkipStrategy, PredictionStrategy>();
builder.Services.AddScoped<SemesterService>();
builder.Services.AddScoped<StudentConsole>();

using IHost host = builder.Build();

CancellationToken token = host.Services.GetRequiredService<IHostApplicationLifetime>().ApplicationStopping;
await host.StartAsync();
try
{
    await using (AsyncServiceScope scope = host.Services.CreateAsyncScope())
    {
        StudentDbContext db = scope.ServiceProvider.GetRequiredService<StudentDbContext>();
        await db.Database.EnsureCreatedAsync(token);
    }

    bool continuous = options.Mode == RunMode.Continuous;
    if (continuous)
    {
        Console.WriteLine("Новый день каждые 5 секунд. Для выхода нажмите любую клавишу.");
    }

    do
    {
        await using AsyncServiceScope scope = host.Services.CreateAsyncScope();
        StudentConsole console = scope.ServiceProvider.GetRequiredService<StudentConsole>();
        if (options.Mode == RunMode.List)
        {
            await console.PrintSessionsAsync(token);
            return 0;
        }

        StudentRunResult? result = await console.RunSemesterAsync(options, teacherUrls, token);
        if (result is null)
        {
            Console.Error.WriteLine("Семестр не найден или завершён. Посмотрите --list или начните новый с --new.");
            return 1;
        }

        if (result.IsExpelled)
        {
            break;
        }
    }
    while (continuous && !token.IsCancellationRequested);

    return 0;
}
catch (OperationCanceledException) when (token.IsCancellationRequested)
{
    Console.WriteLine("Выполнение остановлено.");
    return 0;
}
catch (Exception exception) when (exception is HttpRequestException or SessionNotFoundException
    or Npgsql.NpgsqlException or TaskCanceledException)
{
    Console.Error.WriteLine($"Ошибка: {exception.Message}");
    return 1;
}
finally
{
    await host.StopAsync();
}
