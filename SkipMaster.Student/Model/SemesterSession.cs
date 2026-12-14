namespace SkipMaster.Student.Model;

public sealed class SemesterSession
{
    public int Id { get; init; }

    public int Seed { get; init; }

    public int LastDay { get; set; }

    public int Pleasure { get; set; }

    public bool IsExpelled { get; set; }

    public DateTime CreatedAtUtc { get; init; }

    public DateTime UpdatedAtUtc { get; set; }

    public bool IsFinished => IsExpelled || LastDay >= SemesterInfo.Days;
}
