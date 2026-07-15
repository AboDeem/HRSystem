using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Payroll;
using SMIT.HR.Domain.Payroll.PayrollRuns;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class PayrollRunLineConfiguration : IEntityTypeConfiguration<PayrollRunLine>
{
    public void Configure(EntityTypeBuilder<PayrollRunLine> builder)
    {
        builder.ToTable("PayrollRunLines");

        builder.HasKey(line => line.Id);

        builder.Property(line => line.PayrollRunEmployeeId)
            .IsRequired();

        builder.Property(line => line.SalaryComponentId)
            .IsRequired();

        builder.Property(line => line.ComponentCode)
            .HasMaxLength(30)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(line => line.ComponentNameEnglish)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(line => line.ComponentNameArabic)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(line => line.ComponentType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(line => line.ComponentCategory)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(line => line.IsEarning)
            .IsRequired();

        builder.Property(line => line.IsDeduction)
            .IsRequired();

        builder.Property(line => line.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Ignore(line => line.SignedAmount);

        builder.Property(line => line.CreatedAtUtc)
            .IsRequired();

        builder.Property(line => line.ModifiedAtUtc);

        builder.HasIndex(line => line.SalaryComponentId);

        builder.HasOne<SalaryComponent>()
            .WithMany()
            .HasForeignKey(line => line.SalaryComponentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
