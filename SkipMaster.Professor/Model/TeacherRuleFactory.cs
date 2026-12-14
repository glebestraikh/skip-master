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

    public static TeacherRule CreateForSubject(int seed, Subject subject)
    {
        Random random = new(seed);
        for (int index = 0; index < (int)subject; index++)
        {
            Create(random);
        }

        return Create(random) with { Seed = seed };
    }
}
