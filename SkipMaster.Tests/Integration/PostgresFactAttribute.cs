namespace SkipMaster.Tests.Integration;

public sealed class PostgresFactAttribute : FactAttribute
{
    public PostgresFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("SKIPMASTER_TEST_POSTGRES")))
        {
            Skip = "Интеграционные тесты запускаются через Docker Compose.";
        }
    }
}
