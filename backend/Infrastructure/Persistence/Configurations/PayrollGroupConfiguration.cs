using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Payroll;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class PayrollGroupConfiguration : IEntityTypeConfiguration<PayrollGroup>
{
    public void Configure(EntityTypeBuilder<PayrollGroup> builder)
    {
        builder.ToTable("PayrollGroups");

        builder.HasKey(group => group.Id);

        builder.Property(group => group.Code)
            .HasMaxLength(30)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(group => group.Code)
            .IsUnique();

        builder.Property(group => group.NameEnglish)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(group => group.NameArabic)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(group => group.Description)
            .HasMaxLength(500);

        builder.Property(group => group.IsActive)
            .IsRequired();

        builder.Property(group => group.CreatedAtUtc)
            .IsRequired();

        builder.Property(group => group.ModifiedAtUtc);
    }
}
