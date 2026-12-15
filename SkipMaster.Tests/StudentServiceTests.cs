using SkipMaster.Student.Contracts;
using SkipMaster.Student.Model;
using SkipMaster.Student.Service;
using SkipMaster.Tests.Fakes;

namespace SkipMaster.Tests;

[Trait("Category", "Core")]
public sealed class StudentServiceTests
{
    [Theory]
    [InlineData(false, true, 0, true, 1)]
    [InlineData(false, false, 2, false, 6)]
    [InlineData(true, true, 1, false, 6)]
    [InlineData(true, false, 1, false, 6)]
    public async Task AttendanceAndQuestion(
        bool attendsCalculus,
        bool askedCalculus,
        int expectedPleasure,
        bool expectedExpelled,
        int expectedRequests)
    {
        FakeStudentRepository repository = new();
        int sessionId = await repository.CreateAsync(CancellationToken.None);

        FakeTeacherClient teacherClient = new()
        {
            Handler = (_, request) => new AskTeacherResponse(
                request.Subject == Subject.Calculus && askedCalculus),
        };

        StudentService service = new(repository, teacherClient);
        FixedStrategy strategy = new(_ => [attendsCalculus, true, true, true, true, true]);

        await service.RunSemesterAsync(sessionId, strategy, null, CancellationToken.None);
        DayResult result = repository.SavedDays[0];

        Assert.Equal(expectedPleasure, result.Pleasure);
        Assert.Equal(expectedExpelled, result.IsExpelled);
        Assert.Equal(expectedRequests, teacherClient.Requests.Count(request => request.Day == 1));
        Assert.Equal(expectedExpelled ? 1 : SemesterInfo.Days, repository.SavedDays.Count);
        StudentHistory history = await repository.LoadHistoryAsync(sessionId, CancellationToken.None);
        Assert.Equal(attendsCalculus, history.Attended(1, Subject.Calculus));
        Assert.Equal(attendsCalculus ? askedCalculus : null, history.WasAsked(1, Subject.Calculus));
    }

    [Fact]
    public async Task ExpulsionStopsSemester()
    {
        FakeStudentRepository repository = new();
        FakeTeacherClient teachers = new()
        {
            Handler = (_, request) => new AskTeacherResponse(request.Day == 2),
        };
        StudentService student = new(repository, teachers);
        FixedStrategy strategy = new(_ => [false, true, true, true, true, true]);
        SemesterSession session = await student.StartSemesterAsync(CancellationToken.None);

        await student.RunSemesterAsync(session.Id, strategy, null, CancellationToken.None);
        StudentRunResult result = await student.RunSemesterAsync(session.Id, strategy, null, CancellationToken.None);

        Assert.Equal([2, 0], repository.SavedDays.Select(day => day.Pleasure));
        Assert.True(result.IsExpelled);
        Assert.Equal(2, result.EndDay);
        Assert.Equal(7, teachers.Requests.Count);
        Assert.Null(await repository.FindLatestUnfinishedAsync(CancellationToken.None));
    }

    [Fact]
    public async Task ContinuousModeKeepsTheSameSessionAfterDay100()
    {
        FakeStudentRepository repository = new();
        FakeTeacherClient teachers = new();
        StudentService student = new(repository, teachers);
        FixedStrategy strategy = new(_ => [true, true, true, true, true, true]);
        SemesterSession session = await student.StartSemesterAsync(CancellationToken.None);
        using CancellationTokenSource stop = new();

        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            student.RunSemesterAsync(session.Id, strategy, day =>
            {
                if (day.Day == SemesterInfo.Days + 1)
                {
                    stop.Cancel();
                }
            }, stop.Token, continuous: true));

        Assert.Equal(SemesterInfo.Days + 1, session.LastDay);
        Assert.Equal(session.LastDay, session.Pleasure);
        Assert.Equal(SubjectInfo.All, teachers.InitializedSubjects);
        Assert.All(teachers.Requests, request => Assert.Equal(session.Id, request.SessionId));
        StudentHistory history = await repository.LoadHistoryAsync(session.Id, CancellationToken.None);
        Assert.Equal(session.LastDay, history.DayCount);
    }
}
