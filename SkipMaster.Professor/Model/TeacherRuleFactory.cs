namespace SkipMaster.Professor.Model;

public static class TeacherRuleFactory
{
    public static int SubjectCount { get; } = Enum.GetValues<Subject>().Length;

    public static TeacherRule Create(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);

        QuestionRule rule = (QuestionRule)random.Next(3);
        int firstSubject = random.Next(SubjectCount);
        int secondSubject = (firstSubject + random.Next(1, SubjectCount)) % SubjectCount;

        return new TeacherRule(rule, (Subject)firstSubject, (Subject)secondSubject);
    }
}
