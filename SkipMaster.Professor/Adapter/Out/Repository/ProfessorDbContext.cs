using Microsoft.EntityFrameworkCore;
using SkipMaster.Professor.Model;

namespace SkipMaster.Professor.Adapter.Out.Repository;

public sealed class ProfessorDbContext(DbContextOptions<ProfessorDbContext> options)
    : DbContext(options)
{
    public DbSet<SessionRule> TeacherRules => Set<SessionRule>();

    public DbSet<TeacherAnswer> TeacherAnswers => Set<TeacherAnswer>();

    public DbSet<QueuedAnswer> QueueMessages => Set<QueuedAnswer>();

    public async Task InitializeAsync(CancellationToken token = default)
    {
        await using var transaction = await Database.BeginTransactionAsync(token);
        await Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(1)", token);
        await Database.EnsureCreatedAsync(token);

        await Database.ExecuteSqlRawAsync("""
            DO $$
            BEGIN
                IF EXISTS (SELECT FROM pg_roles WHERE rolname = 'skipmaster_queue') THEN
                    GRANT USAGE ON SCHEMA queue TO skipmaster_queue;
                    GRANT SELECT, UPDATE ("ProcessedAtUtc") ON queue.queue_messages TO skipmaster_queue;
                END IF;
            END $$;
            """, token);

        await transaction.CommitAsync(token);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var rules = modelBuilder.Entity<SessionRule>();
        rules.ToTable("teacher_rules", "teaching");
        rules.HasKey(rule => new { rule.SessionId, rule.Subject });

        var answers = modelBuilder.Entity<TeacherAnswer>();
        answers.ToTable("teacher_answers", "teaching");
        answers.HasKey(answer => new { answer.SessionId, answer.Day, answer.Subject });

        var queue = modelBuilder.Entity<QueuedAnswer>();
        queue.ToTable("queue_messages", "queue");
        queue.HasIndex(message => new { message.SessionId, message.Day, message.Subject }).IsUnique();
        queue.HasIndex(message => message.ProcessedAtUtc);
    }
}
