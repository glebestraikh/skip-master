using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

const int iterations = 10_000;
if (args.Length == 0)
{
    var builder = Host.CreateApplicationBuilder(args);

    builder.Services.AddSingleton<ISkipStrategy, PredictionStrategy>();
    builder.Services.AddSingleton<StudentHistory>();

    builder.Services.AddSingleton(new Random(Random.Shared.Next()));

    builder.Services.AddSingleton<Semester>();

    builder.Services.AddHostedService<SimulationWorker>();
    builder.Services.AddHostedService<KeyboardStopService>();

    using IHost host = builder.Build();
    await host.RunAsync();
    return 0;
}

if (args is ["--once"])
{
    int pleasure = Semester.Run(Random.Shared.Next(), new PredictionStrategy());
    Console.WriteLine($"Удовольствие за семестр: {pleasure}");
    Console.WriteLine($"Среднее удовольствие в день: {(double)pleasure / Semester.Days:F2}");
    return 0;
}

int seed = Random.Shared.Next();
if (args.Length > 2 || args[0] != "--benchmark" ||
    (args.Length == 2 && !int.TryParse(args[1], out seed)))
{
    Console.Error.WriteLine("Использование: SkipMaster [--once | --benchmark [целый сид]]");
    return 1;
}

Random seeds = new(seed);
int total = 0;
int expulsions = 0;
Stopwatch timer = Stopwatch.StartNew();
for (int i = 0; i < iterations; i++)
{
    int pleasure = Semester.Run(seeds.Next(), new PredictionStrategy());
    total += pleasure;
    if (pleasure == 0)
    {
        expulsions++;
    }
}

timer.Stop();
Console.WriteLine($"Семестров: {iterations}, сид серии: {seed}");
Console.WriteLine($"Среднее за семестр: {(double)total / iterations:F3}");
Console.WriteLine($"Вылетов: {expulsions}, время: {timer.Elapsed.TotalSeconds:F2} с");
return 0;
