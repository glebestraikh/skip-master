namespace SkipMaster.Student.Adapter.Out.Repository.Entities;

public sealed class DaySubjectEntity
{
    public int SessionId { get; set; }

    public int Day { get; set; }

    public Subject Subject { get; set; }

    public bool Attended { get; set; }

    public bool Asked { get; set; }

    public SemesterDayEntity? DayRecord { get; set; }
}
