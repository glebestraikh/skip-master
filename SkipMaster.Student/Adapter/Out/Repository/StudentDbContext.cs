using Microsoft.EntityFrameworkCore;
using SkipMaster.Student.Adapter.Out.Repository.Entities;

namespace SkipMaster.Student.Adapter.Out.Repository;

public sealed class StudentDbContext(DbContextOptions<StudentDbContext> options) : DbContext(options)
{
    public DbSet<SemesterSessionEntity> SemesterSessions => Set<SemesterSessionEntity>();

    public DbSet<SemesterDayEntity> SemesterDays => Set<SemesterDayEntity>();

    public DbSet<DaySubjectEntity> DaySubjects => Set<DaySubjectEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(StudentDbContext).Assembly);
}
