namespace SkipMaster.Student.Model;

public static class SubjectInfo
{
    public const int Count = 6;

    public static IReadOnlyList<Subject> All { get; } = Enum.GetValues<Subject>();
}
