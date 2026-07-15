using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Payroll.PayrollRuns;
using SMIT.HR.Domain.Payroll.Wps;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class WpsFileConfiguration : IEntityTypeConfiguration<WpsFile>
{
    public void Configure(EntityTypeBuilder<WpsFile> builder)
    {
        builder.ToTable("WpsFiles");

        builder.HasKey(file => file.Id);

        builder.Property(file => file.PayrollRunId)
            .IsRequired();

        builder.Property(file => file.PayrollPeriodId)
            .IsRequired();

        builder.Property(file => file.PayrollPeriodCode)
            .HasMaxLength(30)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(file => file.PayrollPeriodName)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(file => file.PayrollPeriodStartDate)
            .IsRequired();

        builder.Property(file => file.PayrollPeriodEndDate)
            .IsRequired();

        builder.Property(file => file.PayrollGroupId);

        builder.Property(file => file.PayrollGroupCode)
            .HasMaxLength(30)
            .IsUnicode(false);

        builder.Property(file => file.PayrollGroupNameEnglish)
            .HasMaxLength(150);

        builder.Property(file => file.PayrollGroupNameArabic)
            .HasMaxLength(150);

        builder.Property(file => file.BatchNumber)
            .HasMaxLength(40)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(file => file.ExportFileName)
            .HasMaxLength(160)
            .IsRequired();

        builder.Property(file => file.ExportFormat)
            .HasMaxLength(20)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(file => file.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(file => file.GeneratedAtUtc)
            .IsRequired();

        builder.Property(file => file.GeneratedByUserId);

        builder.Property(file => file.TotalEmployees)
            .IsRequired();

        builder.Property(file => file.TotalAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(file => file.Notes)
            .HasMaxLength(1000);

        builder.Property(file => file.IsActive)
            .IsRequired();

        builder.Property(file => file.CreatedAtUtc)
            .IsRequired();

        builder.Property(file => file.ModifiedAtUtc);

        builder.HasIndex(file => file.BatchNumber)
            .IsUnique();

        builder.HasIndex(file => file.PayrollRunId)
            .IsUnique()
            .HasFilter("[IsActive] = 1");

        builder.HasIndex(file => file.Status);

        builder.HasOne<PayrollRun>()
            .WithMany()
            .HasForeignKey(file => file.PayrollRunId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(file => file.Lines)
            .WithOne()
            .HasForeignKey(line => line.WpsFileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(file => file.Lines)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
