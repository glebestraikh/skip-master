namespace SkipMaster.Student.Adapter.Out.Repository.Entities;

public sealed class SemesterDayEntity
{
    public int SessionId { get; set; }

    public int Day { get; set; }

    public int Pleasure { get; set; }

    public bool IsExpelled { get; set; }

    public DateTime CompletedAtUtc { get; set; }

    public SemesterSessionEntity? Session { get; set; }

    public List<DaySubjectEntity> Subjects { get; set; } = [];
}
