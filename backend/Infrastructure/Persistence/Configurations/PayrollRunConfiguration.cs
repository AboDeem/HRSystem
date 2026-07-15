using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Payroll;
using SMIT.HR.Domain.Payroll.PayrollRuns;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class PayrollRunConfiguration : IEntityTypeConfiguration<PayrollRun>
{
    public void Configure(EntityTypeBuilder<PayrollRun> builder)
    {
        builder.ToTable("PayrollRuns");

        builder.HasKey(run => run.Id);

        builder.Property(run => run.PayrollPeriodId)
            .IsRequired();

        builder.Property(run => run.PayrollGroupId);

        builder.Property(run => run.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(run => run.CalculatedAtUtc);

        builder.Property(run => run.FinalizedAtUtc);

        builder.Property(run => run.Notes)
            .HasMaxLength(1000);

        builder.Property(run => run.CreatedAtUtc)
            .IsRequired();

        builder.Property(run => run.ModifiedAtUtc);

        builder.HasIndex(run => new { run.PayrollPeriodId, run.PayrollGroupId })
            .IsUnique();

        builder.HasOne<PayrollPeriod>()
            .WithMany()
            .HasForeignKey(run => run.PayrollPeriodId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PayrollGroup>()
            .WithMany()
            .HasForeignKey(run => run.PayrollGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(run => run.Employees)
            .WithOne()
            .HasForeignKey(employee => employee.PayrollRunId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(run => run.Employees)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
