using Microsoft.EntityFrameworkCore;
using SkipMaster.Student.Model;

namespace SkipMaster.Student.Adapter.Out.Repository;

public sealed class StudentDbContext(DbContextOptions<StudentDbContext> options) : DbContext(options)
{
    public DbSet<SemesterSession> SemesterSessions => Set<SemesterSession>();

    public DbSet<SemesterDay> SemesterDays => Set<SemesterDay>();

    public DbSet<LessonResult> DaySubjects => Set<LessonResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var sessions = modelBuilder.Entity<SemesterSession>();
        sessions.ToTable("semester_sessions", "simulation");
        sessions.HasIndex(session => new { session.IsExpelled, session.Id });

        var days = modelBuilder.Entity<SemesterDay>();
        days.ToTable("semester_days", "simulation");
        days.HasKey(day => new { day.SessionId, day.Day });
        days.HasOne<SemesterSession>().WithMany().HasForeignKey(day => day.SessionId);

        var subjects = modelBuilder.Entity<LessonResult>();
        subjects.ToTable("day_subjects", "simulation");
        subjects.HasKey(item => new { item.SessionId, item.Day, item.Subject });
        subjects.HasOne<SemesterDay>().WithMany(day => day.Subjects)
            .HasForeignKey(item => new { item.SessionId, item.Day });
    }
}
