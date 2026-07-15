using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Payroll;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class EmployeeSalaryPackageConfiguration : IEntityTypeConfiguration<EmployeeSalaryPackage>
{
    public void Configure(EntityTypeBuilder<EmployeeSalaryPackage> builder)
    {
        builder.ToTable("EmployeeSalaryPackages");

        builder.HasKey(package => package.Id);

        builder.Property(package => package.EmployeeId)
            .IsRequired();

        builder.Property(package => package.PayrollGroupId)
            .IsRequired();

        builder.Property(package => package.EffectiveFrom)
            .IsRequired();

        builder.Property(package => package.EffectiveTo);

        builder.Property(package => package.IsActive)
            .IsRequired();

        builder.Property(package => package.Notes)
            .HasMaxLength(1000);

        builder.Property(package => package.CreatedAtUtc)
            .IsRequired();

        builder.Property(package => package.ModifiedAtUtc);

        builder.HasIndex(package => package.EmployeeId);

        builder.HasIndex(package => package.PayrollGroupId);

        builder.HasOne<SMIT.HR.Domain.Employees.Employee>()
            .WithMany()
            .HasForeignKey(package => package.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PayrollGroup>()
            .WithMany()
            .HasForeignKey(package => package.PayrollGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(package => package.Components)
            .WithOne()
            .HasForeignKey(component => component.EmployeeSalaryPackageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(package => package.Components)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
