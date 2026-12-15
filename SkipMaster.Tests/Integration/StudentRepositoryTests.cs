using SkipMaster.Professor.Adapter.Out.Repository;
using SkipMaster.Professor.Model;
using SkipMaster.Professor.Service;
using SkipMaster.Student.Adapter.Out.Repository;
using SkipMaster.Student.Model;
using SkipMaster.Student.Service;
using SkipMaster.Tests.Fakes;

namespace SkipMaster.Tests.Integration;

[Trait("Category", "Core")]
public sealed class StudentRepositoryTests
{
    [PostgresFact]
    public async Task RestartPreservesTeacherRulesAndPreviousAnswers()
    {
        await using PostgresTestDatabase database = new();
        await database.InitializeAsync();
        CancellationToken token = CancellationToken.None;
        const int id = 1;

        foreach (Subject subject in Enum.GetValues<Subject>())
        {
            foreach (bool restart in new[] { false, true })
            {
                await using var professor = database.CreateContext<ProfessorDbContext>();
                ProfessorRepository repository = new(professor);
                FixedSequenceRandom random = restart ? new() : new(0, 1, 2, 1);
                ProfessorService teacher = new(
                    new ProfessorOptions { Subject = subject }, repository,
                    new FakeHistoryClient(), random, TimeProvider.System);

                await teacher.InitializeSessionAsync(id, token);
                var answer = await teacher.AskAsync(new(id, 1, subject, true), token);

                Assert.True(answer.Asked);
                Assert.Equal(new TeacherRule(QuestionRule.CoinFlip, Subject.LinearAlgebra, Subject.Programming),
                    await repository.FindRuleAsync(id, subject, token));
                random.AssertExhausted();
            }
        }
    }

    [PostgresFact]
    public async Task ResumeAfterDay20MatchesFullSemester()
    {
        await using PostgresTestDatabase database = new();
        await database.InitializeAsync();
        CancellationToken token = CancellationToken.None;
        List<DayResult> expected = [];
        List<DayResult> actual = [];
        int id;

        await using (StudentDbContext context = database.CreateContext<StudentDbContext>())
        {
            StudentRepository repository = new(context, TimeProvider.System);
            StudentService student = new(repository, new FakeTeacherClient());
            SemesterSession full = await student.StartSemesterAsync(token);
            await student.RunSemesterAsync(full.Id, new PredictionStrategy(), expected.Add, token);

            SemesterSession interrupted = await student.StartSemesterAsync(token);
            id = interrupted.Id;
            using CancellationTokenSource stop = new();
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
                student.RunSemesterAsync(id, new PredictionStrategy(), result =>
                {
                    actual.Add(result);
                    if (result.Day == 20)
                    {
                        stop.Cancel();
                    }
                }, stop.Token));
        }

        await using StudentDbContext fresh = database.CreateContext<StudentDbContext>();
        StudentRepository restored = new(fresh, TimeProvider.System);
        SemesterSession? session = await restored.FindLatestUnfinishedAsync(token);
        Assert.NotNull(session);
        Assert.Equal(id, session.Id);
        Assert.Equal(20, session.LastDay);
        Assert.Equal(expected[19].Pleasure, session.Pleasure);
        Assert.False(session.IsExpelled);
        StudentHistory history = await restored.LoadHistoryAsync(id, token);
        Assert.Equal(20, history.DayCount);
        foreach (DayResult day in actual)
        {
            foreach (SubjectOutcome outcome in day.Outcomes)
            {
                Assert.Equal(outcome.Attended, history.Attended(day.Day, outcome.Subject));
                Assert.Equal(outcome.Attended ? outcome.Asked : null, history.WasAsked(day.Day, outcome.Subject));
            }
        }

        StudentService resumed = new(restored, new FakeTeacherClient());
        await resumed.RunSemesterAsync(id, new PredictionStrategy(), actual.Add, token);

        Assert.Equal(SemesterInfo.Days, actual.Count);
        Assert.Equal(SemesterInfo.Days, expected.Count);
        for (int index = 0; index < expected.Count; index++)
        {
            DayResult original = expected[index];
            DayResult restoredDay = actual[index];
            Assert.Equal(original.Day, restoredDay.Day);
            Assert.Equal(original.Pleasure, restoredDay.Pleasure);
            Assert.Equal(original.IsExpelled, restoredDay.IsExpelled);
            Assert.Equal(original.Outcomes, restoredDay.Outcomes);
        }
    }
}
