using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Organization;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("Departments");

        builder.HasKey(department => department.Id);

        builder.Property(department => department.Code)
            .HasMaxLength(20)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(department => department.Code)
            .IsUnique();

        builder.Property(department => department.NameEnglish)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(department => department.NameArabic)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(department => department.Description)
            .HasMaxLength(500);

        builder.Property(department => department.IsActive)
            .IsRequired();

        builder.Property(department => department.CreatedAtUtc)
            .IsRequired();

        builder.Property(department => department.ModifiedAtUtc);
    }
}
