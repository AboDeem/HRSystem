using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Leave;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class HolidayConfiguration : IEntityTypeConfiguration<Holiday>
{
    public void Configure(EntityTypeBuilder<Holiday> builder)
    {
        builder.ToTable("Holidays");

        builder.HasKey(holiday => holiday.Id);

        builder.Property(holiday => holiday.Code)
            .HasMaxLength(30)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(holiday => holiday.Code)
            .IsUnique();

        builder.Property(holiday => holiday.NameEnglish)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(holiday => holiday.NameArabic)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(holiday => holiday.Date)
            .IsRequired();

        builder.Property(holiday => holiday.Description)
            .HasMaxLength(500);

        builder.Property(holiday => holiday.IsActive)
            .IsRequired();

        builder.Property(holiday => holiday.CreatedAtUtc)
            .IsRequired();

        builder.Property(holiday => holiday.ModifiedAtUtc);

        builder.HasIndex(holiday => holiday.Date);
    }
}
