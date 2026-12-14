using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkipMaster.Student.Adapter.Out.Repository.Entities;

namespace SkipMaster.Student.Adapter.Out.Repository.Configurations;

internal sealed class SemesterDayConfiguration : IEntityTypeConfiguration<SemesterDayEntity>
{
    public void Configure(EntityTypeBuilder<SemesterDayEntity> builder)
    {
        builder.ToTable("semester_days", "simulation");
        builder.HasKey(day => new { day.SessionId, day.Day });
        builder.Property(day => day.Pleasure).IsRequired();
        builder.Property(day => day.IsExpelled).IsRequired();
        builder.Property(day => day.CompletedAtUtc).IsRequired();

        builder
            .HasMany(day => day.Subjects)
            .WithOne(subject => subject.DayRecord)
            .HasForeignKey(subject => new { subject.SessionId, subject.Day })
            .OnDelete(DeleteBehavior.Cascade);
    }
}
