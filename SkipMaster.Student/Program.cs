using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SkipMaster.Student.Adapter.In;
using SkipMaster.Student.Adapter.Out.Http;
using SkipMaster.Student.Adapter.Out.Repository;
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

builder.Services.AddDbContext<StudentDbContext>(options => options.UseNpgsql(connection));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton(options);

builder.Services.AddScoped<StudentService>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<ISkipStrategy, PredictionStrategy>();

builder.Services.AddHttpClient<ITeacherClient, TeacherClient>(client =>
    client.Timeout = TimeSpan.FromSeconds(30));

builder.Services.AddHostedService<KeyboardStopService>();
builder.Services.AddHostedService<StudentConsole>();

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

IHost app = builder.Build();

try
{
    await using (var scope = app.Services.CreateAsyncScope())
    {
        await scope.ServiceProvider.GetRequiredService<StudentDbContext>().Database.EnsureCreatedAsync();
    }
}
catch (Npgsql.NpgsqlException exception)
{
    app.Dispose();
    Console.Error.WriteLine($"Ошибка подключения к БД: {exception.Message}");
    return 1;
}

await app.RunAsync();
return Environment.ExitCode;
