using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Attendance;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class ShiftConfiguration : IEntityTypeConfiguration<Shift>
{
    public void Configure(EntityTypeBuilder<Shift> builder)
    {
        builder.ToTable("Shifts");

        builder.HasKey(shift => shift.Id);

        builder.Property(shift => shift.Code)
            .HasMaxLength(30)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(shift => shift.Code)
            .IsUnique();

        builder.Property(shift => shift.NameEnglish)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(shift => shift.NameArabic)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(shift => shift.StartTime)
            .IsRequired();

        builder.Property(shift => shift.EndTime)
            .IsRequired();

        builder.Property(shift => shift.BreakMinutes)
            .IsRequired();

        builder.Property(shift => shift.GracePeriodMinutes)
            .IsRequired();

        builder.Property(shift => shift.IsFlexible)
            .IsRequired();

        builder.Property(shift => shift.Description)
            .HasMaxLength(500);

        builder.Property(shift => shift.IsActive)
            .IsRequired();

        builder.Property(shift => shift.CreatedAtUtc)
            .IsRequired();

        builder.Property(shift => shift.ModifiedAtUtc);
    }
}
