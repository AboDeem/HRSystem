using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Payroll;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class SalaryComponentConfiguration : IEntityTypeConfiguration<SalaryComponent>
{
    public void Configure(EntityTypeBuilder<SalaryComponent> builder)
    {
        builder.ToTable("SalaryComponents");

        builder.HasKey(component => component.Id);

        builder.Property(component => component.Code)
            .HasMaxLength(30)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(component => component.Code)
            .IsUnique();

        builder.Property(component => component.NameEnglish)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(component => component.NameArabic)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(component => component.Type)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(component => component.Category)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(component => component.IsFixed)
            .IsRequired();

        builder.Property(component => component.DefaultAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(component => component.Description)
            .HasMaxLength(500);

        builder.Property(component => component.IsActive)
            .IsRequired();

        builder.Property(component => component.CreatedAtUtc)
            .IsRequired();

        builder.Property(component => component.ModifiedAtUtc);
    }
}
