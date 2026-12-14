using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using SkipMaster.History.Adapter.In;
using SkipMaster.History.Adapter.Out.Queue;
using SkipMaster.History.Adapter.Out.Repository;
using SkipMaster.History.Ports;
using SkipMaster.History.Service;

WebApplicationBuilder builder = WebApplication.CreateBuilder(
    new WebApplicationOptions
    {
        Args = args,
        ContentRootPath = AppContext.BaseDirectory,
    });

string connection = builder.Configuration.GetConnectionString("History")
    ?? throw new InvalidOperationException("Укажите ConnectionStrings__History.");
builder.Services.AddDbContext<HistoryDbContext>(options => options.UseNpgsql(connection));
builder.Services.AddSingleton(TimeProvider.System);
string queueConnection = builder.Configuration.GetConnectionString("Queue")
    ?? throw new InvalidOperationException("Укажите ConnectionStrings__Queue.");
builder.Services.AddDbContext<QueueDbContext>(options => options.UseNpgsql(queueConnection));
builder.Services.AddScoped<HistoryService>();
builder.Services.AddScoped<IHistoryStore, EfHistoryStore>();
builder.Services.AddScoped<IQuestionQueue, EfQuestionQueue>();
builder.Services.Configure<HistoryQueueOptions>(builder.Configuration.GetSection("HistoryQueue"));
builder.Services.AddHostedService<HistoryQueueConsumer>();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

WebApplication app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<HistoryDbContext>().Database.EnsureCreatedAsync();
}

app.MapHistoryEndpoints();

await app.RunAsync();
