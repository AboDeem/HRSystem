using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Payroll.PayrollRuns;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class PayrollPeriodConfiguration : IEntityTypeConfiguration<PayrollPeriod>
{
    public void Configure(EntityTypeBuilder<PayrollPeriod> builder)
    {
        builder.ToTable("PayrollPeriods");

        builder.HasKey(period => period.Id);

        builder.Property(period => period.Code)
            .HasMaxLength(30)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(period => period.Code)
            .IsUnique();

        builder.Property(period => period.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(period => period.StartDate)
            .IsRequired();

        builder.Property(period => period.EndDate)
            .IsRequired();

        builder.Property(period => period.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(period => period.IsActive)
            .IsRequired();

        builder.Property(period => period.CreatedAtUtc)
            .IsRequired();

        builder.Property(period => period.ModifiedAtUtc);
    }
}
