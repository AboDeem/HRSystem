using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Payroll;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class EmployeeSalaryPackageComponentConfiguration
    : IEntityTypeConfiguration<EmployeeSalaryPackageComponent>
{
    public void Configure(EntityTypeBuilder<EmployeeSalaryPackageComponent> builder)
    {
        builder.ToTable("EmployeeSalaryPackageComponents");

        builder.HasKey(component => component.Id);

        builder.Property(component => component.EmployeeSalaryPackageId)
            .IsRequired();

        builder.Property(component => component.SalaryComponentId)
            .IsRequired();

        builder.Property(component => component.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(component => component.CreatedAtUtc)
            .IsRequired();

        builder.Property(component => component.ModifiedAtUtc);

        builder.HasIndex(component => new { component.EmployeeSalaryPackageId, component.SalaryComponentId })
            .IsUnique();

        builder.HasIndex(component => component.SalaryComponentId);

        builder.HasOne<SalaryComponent>()
            .WithMany()
            .HasForeignKey(component => component.SalaryComponentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
