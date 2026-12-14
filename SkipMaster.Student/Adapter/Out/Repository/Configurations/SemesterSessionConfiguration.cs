using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkipMaster.Student.Adapter.Out.Repository.Entities;

namespace SkipMaster.Student.Adapter.Out.Repository.Configurations;

internal sealed class SemesterSessionConfiguration
    : IEntityTypeConfiguration<SemesterSessionEntity>
{
    public void Configure(EntityTypeBuilder<SemesterSessionEntity> builder)
    {
        builder.ToTable("semester_sessions", "simulation");
        builder.HasKey(session => session.Id);
        builder.Property(session => session.Id).UseIdentityByDefaultColumn();

        builder.HasIndex(session => new { session.IsExpelled, session.Id });

        builder
            .HasMany(session => session.Days)
            .WithOne(day => day.Session)
            .HasForeignKey(day => day.SessionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
