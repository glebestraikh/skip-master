namespace SkipMaster.Student.Adapter.In;

internal enum RunMode
{
    Continuous,
    New,
    Continue,
    List,
    Benchmark,
    Help,
}

internal sealed record StudentOptions(RunMode Mode, int? SessionId = null, int? Seed = null)
{
    public static StudentOptions Parse(string[] args) => args switch
    {
        [] => new(RunMode.Continuous),
        ["--new"] => new(RunMode.New),
        ["--continue"] => new(RunMode.Continue),
        ["--continue", var id] when int.TryParse(id, out int number) && number > 0 =>
            new(RunMode.Continue, SessionId: number),
        ["--list"] => new(RunMode.List),
        ["--once"] => new(RunMode.Benchmark),
        ["--once", "--seed", var value] when int.TryParse(value, out int seed) =>
            new(RunMode.Benchmark, Seed: seed),
        ["--help" or "-h"] => new(RunMode.Help),
        _ => throw new ArgumentException("Неверные аргументы. Сид можно указать только с --once."),
    };

    public static void PrintUsage() => Console.WriteLine(
        """
        Без аргументов       новый день каждые 5 секунд
        --new                новый семестр без пауз
        --list               незавершённые семестры
        --continue [ID]      продолжить выбранный семестр или последний незавершённый
        --once [--seed N]    10 000 семестров в памяти без БД и HTTP
        """);
}
