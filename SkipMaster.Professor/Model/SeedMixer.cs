namespace SkipMaster.Professor.Model;

public static class SeedMixer
{
    public static int Mix(int seed, int day, int subject)
    {
        int position = (day - 1) * TeacherRuleFactory.SubjectCount + subject;
        Random random = new(seed);
        for (int i = 0; i < position; i++)
        {
            random.Next();
        }

        return random.Next();
    }
}
