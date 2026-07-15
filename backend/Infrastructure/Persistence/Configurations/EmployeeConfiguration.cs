using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Employees;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");

        builder.HasKey(employee => employee.Id);

        builder.Property(employee => employee.EmployeeNumber)
            .HasMaxLength(20)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(employee => employee.EmployeeNumber)
            .IsUnique();

        builder.Property(employee => employee.DateOfBirth)
            .IsRequired();

        builder.Property(employee => employee.HireDate)
            .IsRequired();

        builder.Property(employee => employee.TerminationDate);

        builder.Property(employee => employee.Gender)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(employee => employee.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(employee => employee.WorkEmail)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(employee => employee.PersonalEmail)
            .HasMaxLength(256);

        builder.Property(employee => employee.MobileNumber)
            .HasMaxLength(20)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(employee => employee.DepartmentCode)
            .HasMaxLength(20)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(employee => employee.DepartmentName)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(employee => employee.JobTitle)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(employee => employee.WorkLocation)
            .HasMaxLength(150);

        builder.Property(employee => employee.ManagerEmployeeId);

        builder.HasIndex(employee => employee.ManagerEmployeeId);

        builder.Property(employee => employee.DepartmentId);

        builder.Property(employee => employee.BranchId);

        builder.Property(employee => employee.JobTitleId);

        builder.HasOne<SMIT.HR.Domain.Organization.Department>()
            .WithMany()
            .HasForeignKey(employee => employee.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<SMIT.HR.Domain.Organization.Branch>()
            .WithMany()
            .HasForeignKey(employee => employee.BranchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<SMIT.HR.Domain.Organization.JobTitle>()
            .WithMany()
            .HasForeignKey(employee => employee.JobTitleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(employee => employee.IsSaudiNational)
            .IsRequired();

        builder.Property(employee => employee.IsGosiEligible)
            .IsRequired();

        builder.Property(employee => employee.CreatedAtUtc)
            .IsRequired();

        builder.Property(employee => employee.ModifiedAtUtc);

        builder.OwnsOne(employee => employee.FullName, fullName =>
        {
            fullName.Property(name => name.English)
                .HasColumnName("FullNameEnglish")
                .HasMaxLength(200)
                .IsRequired();

            fullName.Property(name => name.Arabic)
                .HasColumnName("FullNameArabic")
                .HasMaxLength(200)
                .IsRequired();
        });

        builder.Navigation(employee => employee.FullName)
            .IsRequired();

        // Owned value objects keep the domain expressive while storing everything in one table.
        builder.OwnsOne(employee => employee.IdentityDocument, document =>
        {
            document.Property(value => value.DocumentType)
                .HasColumnName("DocumentType")
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            document.Property(value => value.Number)
                .HasColumnName("DocumentNumber")
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsRequired();

            document.HasIndex(value => new { value.DocumentType, value.Number })
                .IsUnique();
        });

        builder.Navigation(employee => employee.IdentityDocument)
            .IsRequired();

        builder.OwnsOne(employee => employee.BankAccount, bankAccount =>
        {
            bankAccount.Property(value => value.BankName)
                .HasColumnName("BankName")
                .HasMaxLength(150)
                .IsRequired();

            bankAccount.Property(value => value.Iban)
                .HasColumnName("Iban")
                .HasMaxLength(24)
                .IsUnicode(false)
                .IsRequired();
        });

        builder.Navigation(employee => employee.BankAccount)
            .IsRequired();
    }
}
