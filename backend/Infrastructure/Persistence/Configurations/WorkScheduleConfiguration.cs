using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Attendance;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class WorkScheduleConfiguration : IEntityTypeConfiguration<WorkSchedule>
{
    public void Configure(EntityTypeBuilder<WorkSchedule> builder)
    {
        builder.ToTable("WorkSchedules");

        builder.HasKey(schedule => schedule.Id);

        builder.Property(schedule => schedule.Code)
            .HasMaxLength(30)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(schedule => schedule.Code)
            .IsUnique();

        builder.Property(schedule => schedule.NameEnglish)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(schedule => schedule.NameArabic)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(schedule => schedule.ShiftId)
            .IsRequired();

        builder.Property(schedule => schedule.ExpectedDailyHours)
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property(schedule => schedule.IsFlexible)
            .IsRequired();

        builder.Property(schedule => schedule.EffectiveFrom)
            .IsRequired();

        builder.Property(schedule => schedule.EffectiveTo);

        builder.Property(schedule => schedule.Description)
            .HasMaxLength(500);

        builder.Property(schedule => schedule.IsActive)
            .IsRequired();

        builder.Property(schedule => schedule.CreatedAtUtc)
            .IsRequired();

        builder.Property(schedule => schedule.ModifiedAtUtc);

        builder.HasOne<Shift>()
            .WithMany()
            .HasForeignKey(schedule => schedule.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(schedule => schedule.RestDays)
            .WithOne()
            .HasForeignKey(restDay => restDay.WorkScheduleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(schedule => schedule.RestDays)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
