using Microsoft.EntityFrameworkCore;
using Npgsql;
using SkipMaster.History.Model;

namespace SkipMaster.History.Adapter.Out.Repository;

public sealed class HistoryRepository(HistoryDbContext db)
{
    public Task<HistoryEntry?> FindEntryAsync(int sessionId, int day, Subject subject, CancellationToken cancellationToken) =>
        db.HistoryEntries.AsNoTracking().FirstOrDefaultAsync(
            entry => entry.SessionId == sessionId && entry.Day == day && entry.Subject == subject,
            cancellationToken);

    public async Task<IReadOnlyList<HistoryEntry>> FindDayAsync(int sessionId, int day, CancellationToken cancellationToken) =>
        await db.HistoryEntries.AsNoTracking()
            .Where(entry => entry.SessionId == sessionId && entry.Day == day)
            .OrderBy(entry => entry.Subject)
            .ToListAsync(cancellationToken);

    public async Task SaveEntryAsync(HistoryEntry entry, CancellationToken cancellationToken)
    {
        db.HistoryEntries.Add(entry);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // При повторной доставке сохраняем первую запись.
        }

        db.ChangeTracker.Clear();
    }
}
