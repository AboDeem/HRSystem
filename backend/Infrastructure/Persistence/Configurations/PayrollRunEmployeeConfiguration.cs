using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.EmploymentContracts;
using SMIT.HR.Domain.Payroll;
using SMIT.HR.Domain.Payroll.PayrollRuns;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class PayrollRunEmployeeConfiguration : IEntityTypeConfiguration<PayrollRunEmployee>
{
    public void Configure(EntityTypeBuilder<PayrollRunEmployee> builder)
    {
        builder.ToTable("PayrollRunEmployees");

        builder.HasKey(employee => employee.Id);

        builder.Property(employee => employee.PayrollRunId)
            .IsRequired();

        builder.Property(employee => employee.EmployeeId)
            .IsRequired();

        builder.Property(employee => employee.EmployeeNumber)
            .HasMaxLength(20)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(employee => employee.EmployeeNameEnglish)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(employee => employee.EmployeeNameArabic)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(employee => employee.PayrollGroupId)
            .IsRequired();

        builder.Property(employee => employee.PayrollGroupCode)
            .HasMaxLength(30)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(employee => employee.PayrollGroupNameEnglish)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(employee => employee.PayrollGroupNameArabic)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(employee => employee.EmployeeSalaryPackageId)
            .IsRequired();

        builder.Property(employee => employee.EmploymentContractId);

        builder.Property(employee => employee.ContractNumber)
            .HasMaxLength(50)
            .IsUnicode(false);

        builder.Property(employee => employee.ContractType)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(employee => employee.ContractBasicSalary)
            .HasPrecision(18, 2);

        builder.Property(employee => employee.ContractHousingAllowance)
            .HasPrecision(18, 2);

        builder.Property(employee => employee.ContractTransportationAllowance)
            .HasPrecision(18, 2);

        builder.Property(employee => employee.PackageEffectiveFrom)
            .IsRequired();

        builder.Property(employee => employee.PackageEffectiveTo);

        builder.Property(employee => employee.TotalEarnings)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(employee => employee.TotalDeductions)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(employee => employee.NetPay)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(employee => employee.CalculationStatus)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(employee => employee.CalculationNotes)
            .HasMaxLength(500);

        builder.Property(employee => employee.CreatedAtUtc)
            .IsRequired();

        builder.Property(employee => employee.ModifiedAtUtc);

        builder.HasIndex(employee => new { employee.PayrollRunId, employee.EmployeeId })
            .IsUnique();

        builder.HasIndex(employee => employee.EmployeeId);

        builder.HasOne<SMIT.HR.Domain.Employees.Employee>()
            .WithMany()
            .HasForeignKey(employee => employee.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PayrollGroup>()
            .WithMany()
            .HasForeignKey(employee => employee.PayrollGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<EmployeeSalaryPackage>()
            .WithMany()
            .HasForeignKey(employee => employee.EmployeeSalaryPackageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<EmploymentContract>()
            .WithMany()
            .HasForeignKey(employee => employee.EmploymentContractId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(employee => employee.Lines)
            .WithOne()
            .HasForeignKey(line => line.PayrollRunEmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(employee => employee.Lines)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
