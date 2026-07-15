using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Leave;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class LeaveBalanceConfiguration : IEntityTypeConfiguration<LeaveBalance>
{
    public void Configure(EntityTypeBuilder<LeaveBalance> builder)
    {
        builder.ToTable("LeaveBalances");

        builder.HasKey(balance => balance.Id);

        builder.Property(balance => balance.EmployeeId)
            .IsRequired();

        builder.Property(balance => balance.LeaveTypeId)
            .IsRequired();

        builder.Property(balance => balance.Year)
            .IsRequired();

        builder.Property(balance => balance.OpeningBalanceDays)
            .HasPrecision(9, 2)
            .IsRequired();

        builder.Property(balance => balance.AccruedBalanceDays)
            .HasPrecision(9, 2)
            .IsRequired();

        builder.Property(balance => balance.UsedBalanceDays)
            .HasPrecision(9, 2)
            .IsRequired();

        builder.Property(balance => balance.AdjustmentBalanceDays)
            .HasPrecision(9, 2)
            .IsRequired();

        builder.Ignore(balance => balance.AvailableBalanceDays);

        builder.Property(balance => balance.CreatedAtUtc)
            .IsRequired();

        builder.Property(balance => balance.ModifiedAtUtc);

        builder.HasIndex(balance => new { balance.EmployeeId, balance.LeaveTypeId, balance.Year })
            .IsUnique();

        builder.HasOne<SMIT.HR.Domain.Employees.Employee>()
            .WithMany()
            .HasForeignKey(balance => balance.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<LeaveType>()
            .WithMany()
            .HasForeignKey(balance => balance.LeaveTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
