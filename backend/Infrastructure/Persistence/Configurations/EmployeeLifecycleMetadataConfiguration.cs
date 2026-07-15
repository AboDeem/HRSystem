using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Employees.Lifecycle;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class EmployeeLifecycleMetadataConfiguration : IEntityTypeConfiguration<EmployeeLifecycleMetadata>
{
    public void Configure(EntityTypeBuilder<EmployeeLifecycleMetadata> builder)
    {
        builder.ToTable("EmployeeLifecycleMetadata");

        builder.HasKey(metadata => metadata.Id);

        builder.Property(metadata => metadata.EmployeeId)
            .IsRequired();

        builder.HasIndex(metadata => metadata.EmployeeId)
            .IsUnique();

        builder.Property(metadata => metadata.OnboardingStatus)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(metadata => metadata.OffboardingStatus)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(metadata => metadata.IsProbationTrackingEnabled)
            .IsRequired();

        builder.Property(metadata => metadata.ProbationStartDate);

        builder.Property(metadata => metadata.ProbationEndDate);

        builder.Property(metadata => metadata.ProbationReviewDueDate);

        builder.Property(metadata => metadata.IsContractExpiryTrackingEnabled)
            .IsRequired();

        builder.Property(metadata => metadata.ContractExpiryNotificationDays)
            .IsRequired();

        builder.Property(metadata => metadata.IsDocumentExpiryTrackingEnabled)
            .IsRequired();

        builder.Property(metadata => metadata.DocumentExpiryNotificationDays)
            .IsRequired();

        builder.Property(metadata => metadata.Notes)
            .HasMaxLength(1000);

        builder.Property(metadata => metadata.CreatedAtUtc)
            .IsRequired();

        builder.Property(metadata => metadata.ModifiedAtUtc);

        builder.HasOne<SMIT.HR.Domain.Employees.Employee>()
            .WithMany()
            .HasForeignKey(metadata => metadata.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
