using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Leave;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class LeaveTypeConfiguration : IEntityTypeConfiguration<LeaveType>
{
    public void Configure(EntityTypeBuilder<LeaveType> builder)
    {
        builder.ToTable("LeaveTypes");

        builder.HasKey(leaveType => leaveType.Id);

        builder.Property(leaveType => leaveType.Code)
            .HasMaxLength(30)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(leaveType => leaveType.Code)
            .IsUnique();

        builder.Property(leaveType => leaveType.NameEnglish)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(leaveType => leaveType.NameArabic)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(leaveType => leaveType.Category)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(leaveType => leaveType.IsPaid)
            .IsRequired();

        builder.Property(leaveType => leaveType.RequiresBalance)
            .IsRequired();

        builder.Property(leaveType => leaveType.AllowNegativeBalance)
            .IsRequired();

        builder.Property(leaveType => leaveType.MaxNegativeBalanceDays)
            .HasPrecision(9, 2)
            .IsRequired();

        builder.Property(leaveType => leaveType.Description)
            .HasMaxLength(500);

        builder.Property(leaveType => leaveType.IsActive)
            .IsRequired();

        builder.Property(leaveType => leaveType.CreatedAtUtc)
            .IsRequired();

        builder.Property(leaveType => leaveType.ModifiedAtUtc);
    }
}
