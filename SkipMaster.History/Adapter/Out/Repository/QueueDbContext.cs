using Microsoft.EntityFrameworkCore;
using SkipMaster.History.Model;

namespace SkipMaster.History.Adapter.Out.Repository;

public sealed class QueueDbContext(DbContextOptions<QueueDbContext> options) : DbContext(options)
{
    public DbSet<QueueMessage> QueueMessages => Set<QueueMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<QueueMessage>().ToTable("queue_messages", "queue", t => t.ExcludeFromMigrations());
    }
}
