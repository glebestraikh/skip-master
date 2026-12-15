using Microsoft.EntityFrameworkCore;
using Npgsql;
using SkipMaster.History.Adapter.Out.Repository;
using SkipMaster.Professor.Adapter.Out.Repository;
using SkipMaster.Student.Adapter.Out.Repository;

namespace SkipMaster.Tests.Integration;

internal sealed class PostgresTestDatabase : IAsyncDisposable
{
    private readonly Dictionary<Type, string> _databases = [];
    private string _adminConnectionString = string.Empty;

    public async Task InitializeAsync()
    {
        _adminConnectionString = Environment.GetEnvironmentVariable("SKIPMASTER_TEST_POSTGRES")
            ?? throw new InvalidOperationException("Запустите интеграционные тесты через Docker Compose.");

        await using var connection = new NpgsqlConnection(_adminConnectionString);
        await connection.OpenAsync();
        foreach (Type type in new[] { typeof(StudentDbContext), typeof(ProfessorDbContext), typeof(HistoryDbContext) })
        {
            string name = $"skipmaster_test_{Guid.NewGuid():N}";
            await using var command = new NpgsqlCommand($"CREATE DATABASE {name}", connection);
            await command.ExecuteNonQueryAsync();
            _databases.Add(type, name);
        }

        await using var student = CreateContext<StudentDbContext>();
        await using var professor = CreateContext<ProfessorDbContext>();
        await using var history = CreateContext<HistoryDbContext>();
        await student.Database.EnsureCreatedAsync();
        await professor.InitializeAsync();
        await history.Database.EnsureCreatedAsync();
    }

    public T CreateContext<T>() where T : DbContext
    {
        Type owner = typeof(T) == typeof(QueueDbContext) ? typeof(ProfessorDbContext) : typeof(T);
        var builder = new NpgsqlConnectionStringBuilder(_adminConnectionString)
        {
            Database = _databases[owner],
            Pooling = false,
        };
        var options = new DbContextOptionsBuilder<T>().UseNpgsql(builder.ConnectionString).Options;
        return (T)Activator.CreateInstance(typeof(T), options)!;
    }

    public async ValueTask DisposeAsync()
    {
        if (_databases.Count == 0)
        {
            return;
        }

        await using var connection = new NpgsqlConnection(_adminConnectionString);
        await connection.OpenAsync();
        foreach (string name in _databases.Values)
        {
            await using var command = new NpgsqlCommand($"DROP DATABASE IF EXISTS {name} WITH (FORCE)", connection);
            await command.ExecuteNonQueryAsync();
        }
    }
}
