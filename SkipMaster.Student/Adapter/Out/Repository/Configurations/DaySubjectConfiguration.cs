using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkipMaster.Student.Adapter.Out.Repository.Entities;

namespace SkipMaster.Student.Adapter.Out.Repository.Configurations;

internal sealed class DaySubjectConfiguration : IEntityTypeConfiguration<DaySubjectEntity>
{
    public void Configure(EntityTypeBuilder<DaySubjectEntity> builder)
    {
        builder.ToTable("day_subjects", "simulation");
        builder.HasKey(subject => new { subject.SessionId, subject.Day, subject.Subject });
    }
}
