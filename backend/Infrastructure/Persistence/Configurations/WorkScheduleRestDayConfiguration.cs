using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Attendance;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class WorkScheduleRestDayConfiguration : IEntityTypeConfiguration<WorkScheduleRestDay>
{
    public void Configure(EntityTypeBuilder<WorkScheduleRestDay> builder)
    {
        builder.ToTable("WorkScheduleRestDays");

        builder.HasKey(restDay => restDay.Id);

        builder.Property(restDay => restDay.WorkScheduleId)
            .IsRequired();

        builder.Property(restDay => restDay.DayOfWeek)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(restDay => restDay.CreatedAtUtc)
            .IsRequired();

        builder.Property(restDay => restDay.ModifiedAtUtc);

        builder.HasIndex(restDay => new { restDay.WorkScheduleId, restDay.DayOfWeek })
            .IsUnique();
    }
}
