using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Payroll.Payslips;
using SMIT.HR.Domain.Payroll.PayrollRuns;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class PayslipConfiguration : IEntityTypeConfiguration<Payslip>
{
    public void Configure(EntityTypeBuilder<Payslip> builder)
    {
        builder.ToTable("Payslips");

        builder.HasKey(payslip => payslip.Id);

        builder.Property(payslip => payslip.PayrollRunId)
            .IsRequired();

        builder.Property(payslip => payslip.PayrollRunEmployeeId)
            .IsRequired();

        builder.Property(payslip => payslip.EmployeeId)
            .IsRequired();

        builder.Property(payslip => payslip.EmployeeNumber)
            .HasMaxLength(20)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(payslip => payslip.EmployeeNameEnglish)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(payslip => payslip.EmployeeNameArabic)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(payslip => payslip.PayrollPeriodId)
            .IsRequired();

        builder.Property(payslip => payslip.PayrollPeriodCode)
            .HasMaxLength(30)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(payslip => payslip.PayrollPeriodName)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(payslip => payslip.PayrollPeriodStartDate)
            .IsRequired();

        builder.Property(payslip => payslip.PayrollPeriodEndDate)
            .IsRequired();

        builder.Property(payslip => payslip.PayrollGroupId)
            .IsRequired();

        builder.Property(payslip => payslip.PayrollGroupCode)
            .HasMaxLength(30)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(payslip => payslip.PayrollGroupNameEnglish)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(payslip => payslip.PayrollGroupNameArabic)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(payslip => payslip.EmploymentContractId);

        builder.Property(payslip => payslip.ContractNumber)
            .HasMaxLength(50)
            .IsUnicode(false);

        builder.Property(payslip => payslip.ContractType)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(payslip => payslip.ContractBasicSalary)
            .HasPrecision(18, 2);

        builder.Property(payslip => payslip.ContractHousingAllowance)
            .HasPrecision(18, 2);

        builder.Property(payslip => payslip.ContractTransportationAllowance)
            .HasPrecision(18, 2);

        builder.Property(payslip => payslip.GrossEarnings)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(payslip => payslip.TotalDeductions)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(payslip => payslip.NetSalary)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(payslip => payslip.GeneratedAtUtc)
            .IsRequired();

        builder.Property(payslip => payslip.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(payslip => payslip.CreatedAtUtc)
            .IsRequired();

        builder.Property(payslip => payslip.ModifiedAtUtc);

        builder.HasIndex(payslip => payslip.PayrollRunEmployeeId)
            .IsUnique();

        builder.HasIndex(payslip => new { payslip.PayrollRunId, payslip.EmployeeId })
            .IsUnique();

        builder.HasIndex(payslip => payslip.EmployeeId);

        builder.HasOne<PayrollRun>()
            .WithMany()
            .HasForeignKey(payslip => payslip.PayrollRunId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PayrollRunEmployee>()
            .WithMany()
            .HasForeignKey(payslip => payslip.PayrollRunEmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<SMIT.HR.Domain.Employees.Employee>()
            .WithMany()
            .HasForeignKey(payslip => payslip.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(payslip => payslip.Lines)
            .WithOne()
            .HasForeignKey(line => line.PayslipId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(payslip => payslip.Lines)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
