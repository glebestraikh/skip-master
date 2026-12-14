namespace SkipMaster.Student.Adapter.Out.Repository.Entities;

public sealed class SemesterSessionEntity
{
    public int Id { get; set; }

    public int Seed { get; set; }

    public int LastDay { get; set; }

    public int Pleasure { get; set; }

    public bool IsExpelled { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public List<SemesterDayEntity> Days { get; set; } = [];
}
