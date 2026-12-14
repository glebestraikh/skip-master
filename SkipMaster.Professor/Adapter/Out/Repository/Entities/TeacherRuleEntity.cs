using SkipMaster.Professor.Model;

namespace SkipMaster.Professor.Adapter.Out.Repository.Entities;

public sealed class TeacherRuleEntity
{
    public int SessionId { get; set; }

    public Subject Subject { get; set; }

    public QuestionRule Rule { get; set; }

    public Subject FirstSubject { get; set; }

    public Subject SecondSubject { get; set; }
}
