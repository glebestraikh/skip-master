using System.Diagnostics;
using SkipMaster.Student.Model;

namespace SkipMaster.Student.Service;

public static class StrategyBenchmark
{
    private enum Rule { CoinFlip, CopyYesterday, ExactlyOneYesterday }

    public static void Run(int seed)
    {
        const int iterations = 10_000;
        Random seeds = new(seed);
        int total = 0;
        int expulsions = 0;
        Stopwatch timer = Stopwatch.StartNew();

        for (int i = 0; i < iterations; i++)
        {
            int pleasure = RunSemester(seeds.Next(), new PredictionStrategy());
            total += pleasure;
            if (pleasure == 0)
            {
                expulsions++;
            }
        }

        timer.Stop();
        Console.WriteLine($"Семестров: {iterations}, сид серии: {seed}");
        Console.WriteLine($"Среднее за семестр: {(double)total / iterations:F3}");
        Console.WriteLine($"Вылетов: {expulsions}, время: {timer.Elapsed.TotalSeconds:F2} с");
    }

    public static int RunSemester(int seed, ISkipStrategy strategy)
    {
        Random random = new(seed);
        var teachers = new (Rule Rule, int First, int Second)[SubjectInfo.Count];
        for (int i = 0; i < teachers.Length; i++)
        {
            Rule rule = (Rule)random.Next(3);
            int first = random.Next(SubjectInfo.Count);
            int second = (first + random.Next(1, SubjectInfo.Count)) % SubjectInfo.Count;
            teachers[i] = (rule, first, second);
        }

        StudentHistory history = new();
        bool[] yesterday = new bool[SubjectInfo.Count];
        bool[] today = new bool[SubjectInfo.Count];
        int pleasure = 0;

        for (int day = 1; day <= SemesterInfo.Days; day++)
        {
            bool[] attend = strategy.DecideDay(day, history);
            history.StartDay();
            pleasure++;

            for (int subject = 0; subject < teachers.Length; subject++)
            {
                var teacher = teachers[subject];
                today[subject] = teacher.Rule switch
                {
                    Rule.CoinFlip => random.Next(2) == 1,
                    Rule.CopyYesterday => yesterday[teacher.First],
                    Rule.ExactlyOneYesterday => yesterday[teacher.First] != yesterday[teacher.Second],
                    _ => throw new InvalidOperationException(),
                };

                if (attend[subject])
                {
                    history.RecordAttendance(day, subject, today[subject]);
                }
                else if (today[subject])
                {
                    return 0;
                }
                else
                {
                    pleasure++;
                }
            }

            (yesterday, today) = (today, yesterday);
        }

        return pleasure;
    }
}
