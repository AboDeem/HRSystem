using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Organization;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class JobTitleConfiguration : IEntityTypeConfiguration<JobTitle>
{
    public void Configure(EntityTypeBuilder<JobTitle> builder)
    {
        builder.ToTable("JobTitles");

        builder.HasKey(jobTitle => jobTitle.Id);

        builder.Property(jobTitle => jobTitle.Code)
            .HasMaxLength(20)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(jobTitle => jobTitle.Code)
            .IsUnique();

        builder.Property(jobTitle => jobTitle.NameEnglish)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(jobTitle => jobTitle.NameArabic)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(jobTitle => jobTitle.Description)
            .HasMaxLength(500);

        builder.Property(jobTitle => jobTitle.IsActive)
            .IsRequired();

        builder.Property(jobTitle => jobTitle.CreatedAtUtc)
            .IsRequired();

        builder.Property(jobTitle => jobTitle.ModifiedAtUtc);
    }
}
