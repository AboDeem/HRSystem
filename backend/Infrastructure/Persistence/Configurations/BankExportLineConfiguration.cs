using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Payroll.BankExports;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class BankExportLineConfiguration : IEntityTypeConfiguration<BankExportLine>
{
    public void Configure(EntityTypeBuilder<BankExportLine> builder)
    {
        builder.ToTable("BankExportLines");

        builder.HasKey(line => line.Id);

        builder.Property(line => line.BankExportBatchId)
            .IsRequired();

        builder.Property(line => line.EmployeeId)
            .IsRequired();

        builder.Property(line => line.EmployeeNumber)
            .HasMaxLength(20)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(line => line.EmployeeNameEnglish)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(line => line.EmployeeNameArabic)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(line => line.BankName)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(line => line.Iban)
            .HasMaxLength(24)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(line => line.NetSalary)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(line => line.PayrollPeriodStartDate)
            .IsRequired();

        builder.Property(line => line.PayrollPeriodEndDate)
            .IsRequired();

        builder.Property(line => line.PaymentReference)
            .HasMaxLength(80)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(line => line.Notes)
            .HasMaxLength(1000);

        builder.Property(line => line.ValidationErrors)
            .HasMaxLength(1000);

        builder.Property(line => line.CreatedAtUtc)
            .IsRequired();

        builder.Property(line => line.ModifiedAtUtc);

        builder.HasIndex(line => line.BankExportBatchId);

        builder.HasIndex(line => line.EmployeeId);

        builder.HasIndex(line => line.PaymentReference)
            .IsUnique();
    }
}
