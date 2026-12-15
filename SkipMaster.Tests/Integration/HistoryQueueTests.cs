using SkipMaster.History.Adapter.Out.Repository;
using SkipMaster.History.Model;
using SkipMaster.History.Service;
using SkipMaster.Professor.Adapter.Out.Repository;
using SkipMaster.Professor.Model;

namespace SkipMaster.Tests.Integration;

[Trait("Category", "Core")]
public sealed class HistoryQueueTests
{
    [PostgresFact]
    public async Task ReadWaitsForTheQueuedAnswer()
    {
        await using PostgresTestDatabase database = new();
        await database.InitializeAsync();
        await using var professor = database.CreateContext<ProfessorDbContext>();
        await using var queueDb = database.CreateContext<QueueDbContext>();
        await using var readerDb = database.CreateContext<HistoryDbContext>();
        await using var writerDb = database.CreateContext<HistoryDbContext>();
        CancellationToken token = CancellationToken.None;

        ProfessorRepository teacher = new(professor);
        TeacherAnswer answer = new(10, 1, Subject.Calculus, false, true, DateTime.UtcNow);
        await teacher.SaveAnswerAndEnqueueAsync(answer, token);

        QuestionQueue queue = new(queueDb, TimeProvider.System);
        HistoryService reader = new(new HistoryRepository(readerDb), queue, TimeProvider.System);
        HistoryService worker = new(new HistoryRepository(writerDb), queue, TimeProvider.System);

        Task<HistoryEntry> pending = reader.WaitForEntryAsync(
            10, 1, Subject.Calculus, TimeSpan.FromSeconds(5), token);
        Assert.False(pending.IsCompleted);

        Assert.Equal(1, await worker.ProcessQueueAsync(10, token));
        Assert.True((await pending).Asked);
        Assert.Equal(0, await worker.ProcessQueueAsync(10, token));
    }
}
