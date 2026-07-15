using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Organization;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("Branches");

        builder.HasKey(branch => branch.Id);

        builder.Property(branch => branch.Code)
            .HasMaxLength(20)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(branch => branch.Code)
            .IsUnique();

        builder.Property(branch => branch.NameEnglish)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(branch => branch.NameArabic)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(branch => branch.City)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(branch => branch.Address)
            .HasMaxLength(300);

        builder.Property(branch => branch.IsActive)
            .IsRequired();

        builder.Property(branch => branch.CreatedAtUtc)
            .IsRequired();

        builder.Property(branch => branch.ModifiedAtUtc);
    }
}
