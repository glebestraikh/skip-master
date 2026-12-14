namespace SkipMaster.Professor.Service;

public sealed class TeacherOptions
{
    public required Subject Subject { get; init; }

    public TimeSpan HistoryTimeout { get; init; } = TimeSpan.FromSeconds(10);
}
