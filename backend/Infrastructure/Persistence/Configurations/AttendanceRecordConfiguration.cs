using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Attendance;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class AttendanceRecordConfiguration : IEntityTypeConfiguration<AttendanceRecord>
{
    public void Configure(EntityTypeBuilder<AttendanceRecord> builder)
    {
        builder.ToTable("AttendanceRecords");

        builder.HasKey(record => record.Id);

        builder.Property(record => record.EmployeeId)
            .IsRequired();

        builder.Property(record => record.WorkDate)
            .IsRequired();

        builder.Property(record => record.CheckInTime);

        builder.Property(record => record.CheckOutTime);

        builder.Property(record => record.SourceType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(record => record.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(record => record.ShiftId);

        builder.Property(record => record.WorkScheduleId);

        builder.Property(record => record.SourceReference)
            .HasMaxLength(200);

        builder.Property(record => record.OvertimeMinutes)
            .IsRequired();

        builder.Property(record => record.Notes)
            .HasMaxLength(1000);

        builder.Property(record => record.CreatedAtUtc)
            .IsRequired();

        builder.Property(record => record.ModifiedAtUtc);

        builder.HasIndex(record => new { record.EmployeeId, record.WorkDate });

        builder.HasIndex(record => record.ShiftId);

        builder.HasIndex(record => record.WorkScheduleId);

        builder.HasOne<SMIT.HR.Domain.Employees.Employee>()
            .WithMany()
            .HasForeignKey(record => record.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Shift>()
            .WithMany()
            .HasForeignKey(record => record.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<WorkSchedule>()
            .WithMany()
            .HasForeignKey(record => record.WorkScheduleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
