using Microsoft.EntityFrameworkCore;
using SkipMaster.History.Model;

namespace SkipMaster.History.Adapter.Out.Repository;

public sealed class HistoryDbContext(DbContextOptions<HistoryDbContext> options)
    : DbContext(options)
{
    public DbSet<HistoryEntry> HistoryEntries => Set<HistoryEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entries = modelBuilder.Entity<HistoryEntry>();
        entries.ToTable("history_entries", "history");
        entries.HasKey(entry => new { entry.SessionId, entry.Day, entry.Subject });
    }
}
