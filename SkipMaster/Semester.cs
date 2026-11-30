internal static class Semester
{
    public const int Days = 100;
    public const int SubjectCount = 6;

    public static int Run(int seed, ISkipStrategy strategy)
    {
        Random random = new(seed);
        Teacher[] teachers = new Teacher[SubjectCount];
        for (int subject = 0; subject < SubjectCount; subject++)
        {
            teachers[subject] = Teacher.Create(random);
        }

        StudentHistory history = new();
        bool[] yesterday = new bool[SubjectCount];
        bool[] today = new bool[SubjectCount];
        int pleasure = 0;
        for (int day = 1; day <= Days; day++)
        {
            bool[] attend = strategy.DecideDay(day, history);
            pleasure++;
            for (int subject = 0; subject < SubjectCount; subject++)
            {
                today[subject] = teachers[subject].Asks(yesterday, random);
                if (attend[subject])
                {
                    history.RecordAttendance(day, subject, today[subject]);
                }
                else
                {
                    if (today[subject])
                    {
                        return 0;
                    }
                    else
                    {
                        pleasure++;
                    }
                }
            }

            (yesterday, today) = (today, yesterday);
        }

        return pleasure;
    }
}
