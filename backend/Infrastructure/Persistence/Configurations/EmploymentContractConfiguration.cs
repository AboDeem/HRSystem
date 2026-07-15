using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.EmploymentContracts;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class EmploymentContractConfiguration : IEntityTypeConfiguration<EmploymentContract>
{
    public void Configure(EntityTypeBuilder<EmploymentContract> builder)
    {
        builder.ToTable("EmploymentContracts");

        builder.HasKey(contract => contract.Id);

        builder.Property(contract => contract.EmployeeId)
            .IsRequired();

        builder.Property(contract => contract.ContractNumber)
            .HasMaxLength(50)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(contract => contract.ContractNumber)
            .IsUnique();

        builder.Property(contract => contract.ContractType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(contract => contract.StartDate)
            .IsRequired();

        builder.Property(contract => contract.EndDate);

        builder.Property(contract => contract.BasicSalary)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(contract => contract.HousingAllowance)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(contract => contract.TransportationAllowance)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(contract => contract.JobTitleId);

        builder.Property(contract => contract.DepartmentId);

        builder.Property(contract => contract.BranchId);

        builder.Property(contract => contract.IsActive)
            .IsRequired();

        builder.Property(contract => contract.Notes)
            .HasMaxLength(1000);

        builder.Property(contract => contract.CreatedAtUtc)
            .IsRequired();

        builder.Property(contract => contract.ModifiedAtUtc);

        builder.HasIndex(contract => contract.EmployeeId);

        builder.HasIndex(contract => contract.JobTitleId);

        builder.HasIndex(contract => contract.DepartmentId);

        builder.HasIndex(contract => contract.BranchId);

        builder.HasOne<SMIT.HR.Domain.Employees.Employee>()
            .WithMany()
            .HasForeignKey(contract => contract.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<SMIT.HR.Domain.Organization.JobTitle>()
            .WithMany()
            .HasForeignKey(contract => contract.JobTitleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<SMIT.HR.Domain.Organization.Department>()
            .WithMany()
            .HasForeignKey(contract => contract.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<SMIT.HR.Domain.Organization.Branch>()
            .WithMany()
            .HasForeignKey(contract => contract.BranchId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
