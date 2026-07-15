using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Attendance;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class AttendanceJustificationConfiguration : IEntityTypeConfiguration<AttendanceJustification>
{
    public void Configure(EntityTypeBuilder<AttendanceJustification> builder)
    {
        builder.ToTable("AttendanceJustifications");

        builder.HasKey(justification => justification.Id);

        builder.Property(justification => justification.EmployeeId)
            .IsRequired();

        builder.Property(justification => justification.AttendanceRecordId);

        builder.Property(justification => justification.WorkDate)
            .IsRequired();

        builder.Property(justification => justification.JustificationType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(justification => justification.Reason)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(justification => justification.Notes)
            .HasMaxLength(1000);

        builder.Property(justification => justification.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(justification => justification.CreatedAtUtc)
            .IsRequired();

        builder.Property(justification => justification.ModifiedAtUtc);

        builder.HasIndex(justification => new { justification.EmployeeId, justification.WorkDate });

        builder.HasIndex(justification => justification.AttendanceRecordId);

        builder.HasOne<SMIT.HR.Domain.Employees.Employee>()
            .WithMany()
            .HasForeignKey(justification => justification.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<AttendanceRecord>()
            .WithMany()
            .HasForeignKey(justification => justification.AttendanceRecordId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
