using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Payroll.BankExports;
using SMIT.HR.Domain.Payroll.PayrollRuns;
using SMIT.HR.Domain.Payroll.Wps;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class BankExportBatchConfiguration : IEntityTypeConfiguration<BankExportBatch>
{
    public void Configure(EntityTypeBuilder<BankExportBatch> builder)
    {
        builder.ToTable("BankExportBatches");

        builder.HasKey(batch => batch.Id);

        builder.Property(batch => batch.PayrollRunId)
            .IsRequired();

        builder.Property(batch => batch.WpsFileId);

        builder.Property(batch => batch.PayrollPeriodId)
            .IsRequired();

        builder.Property(batch => batch.PayrollPeriodCode)
            .HasMaxLength(30)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(batch => batch.PayrollPeriodName)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(batch => batch.PayrollPeriodStartDate)
            .IsRequired();

        builder.Property(batch => batch.PayrollPeriodEndDate)
            .IsRequired();

        builder.Property(batch => batch.PayrollGroupId);

        builder.Property(batch => batch.PayrollGroupCode)
            .HasMaxLength(30)
            .IsUnicode(false);

        builder.Property(batch => batch.PayrollGroupNameEnglish)
            .HasMaxLength(150);

        builder.Property(batch => batch.PayrollGroupNameArabic)
            .HasMaxLength(150);

        builder.Property(batch => batch.BatchNumber)
            .HasMaxLength(40)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(batch => batch.BankName)
            .HasMaxLength(150);

        builder.Property(batch => batch.BankCode)
            .HasMaxLength(30)
            .IsUnicode(false);

        builder.Property(batch => batch.ExportFileName)
            .HasMaxLength(160)
            .IsRequired();

        builder.Property(batch => batch.ExportFormat)
            .HasMaxLength(20)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(batch => batch.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(batch => batch.GeneratedAtUtc)
            .IsRequired();

        builder.Property(batch => batch.GeneratedByUserId);

        builder.Property(batch => batch.TotalEmployees)
            .IsRequired();

        builder.Property(batch => batch.TotalAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(batch => batch.Notes)
            .HasMaxLength(1000);

        builder.Property(batch => batch.IsActive)
            .IsRequired();

        builder.Property(batch => batch.CreatedAtUtc)
            .IsRequired();

        builder.Property(batch => batch.ModifiedAtUtc);

        builder.HasIndex(batch => batch.BatchNumber)
            .IsUnique();

        builder.HasIndex(batch => batch.PayrollRunId)
            .IsUnique()
            .HasFilter("[IsActive] = 1");

        builder.HasIndex(batch => batch.WpsFileId);

        builder.HasIndex(batch => batch.Status);

        builder.HasOne<PayrollRun>()
            .WithMany()
            .HasForeignKey(batch => batch.PayrollRunId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<WpsFile>()
            .WithMany()
            .HasForeignKey(batch => batch.WpsFileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(batch => batch.Lines)
            .WithOne()
            .HasForeignKey(line => line.BankExportBatchId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(batch => batch.Lines)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
