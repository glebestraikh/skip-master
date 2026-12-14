namespace SkipMaster.Professor.Service;

public sealed class ProfessorOptions
{
    public required Subject Subject { get; init; }

    public TimeSpan HistoryTimeout { get; init; } = TimeSpan.FromSeconds(10);
}
