using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using SkipMaster.Professor.Adapter.In;
using SkipMaster.Professor.Adapter.Out.Http;
using SkipMaster.Professor.Adapter.Out.Repository;
using SkipMaster.Professor.Service;

WebApplicationBuilder builder = WebApplication.CreateBuilder(
    new WebApplicationOptions
    {
        Args = args,
        ContentRootPath = AppContext.BaseDirectory,
    });

string? subjectName = builder.Configuration["subject"];

if (!Enum.TryParse(subjectName, ignoreCase: true, out Subject subject) ||
    !Enum.IsDefined(subject))
{
    Console.Error.WriteLine(
        "Укажите предмет: --subject <Calculus|LinearAlgebra|DiscreteMath|Programming|Physics|English>.");
    return 1;
}

string connection = builder.Configuration.GetConnectionString("Professor")
    ?? throw new InvalidOperationException("Укажите ConnectionStrings__Professor.");

builder.Services.AddDbContext<ProfessorDbContext>(options => options.UseNpgsql(connection));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton(Random.Shared);

builder.Services.AddScoped<ProfessorService>();
builder.Services.AddScoped<IProfessorRepository, ProfessorRepository>();

builder.Services.AddSingleton(new ProfessorOptions
{
    Subject = subject,
    HistoryTimeout = TimeSpan.FromSeconds(builder.Configuration.GetValue("Teacher:HistoryTimeoutSeconds", 10d)),
});

string historyUrl = builder.Configuration["History:BaseUrl"] ?? "http://localhost:5100";
builder.Services.AddHttpClient<IHistoryClient, HistoryClient>(client =>
{
    client.BaseAddress = new Uri(historyUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

WebApplication app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<ProfessorDbContext>().InitializeAsync();
}

app.MapProfessorEndpoints();

await app.RunAsync();

return 0;
