using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Approvals;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class ApprovalWorkflowDefinitionConfiguration : IEntityTypeConfiguration<ApprovalWorkflowDefinition>
{
    public void Configure(EntityTypeBuilder<ApprovalWorkflowDefinition> builder)
    {
        builder.ToTable("ApprovalWorkflowDefinitions");

        builder.HasKey(definition => definition.Id);

        builder.Property(definition => definition.Code)
            .HasMaxLength(50)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(definition => definition.Code)
            .IsUnique();

        builder.Property(definition => definition.NameEnglish)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(definition => definition.NameArabic)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(definition => definition.Description)
            .HasMaxLength(500);

        builder.Property(definition => definition.RequiresApproval)
            .IsRequired();

        builder.Property(definition => definition.IsActive)
            .IsRequired();

        builder.Property(definition => definition.CreatedAtUtc)
            .IsRequired();

        builder.Property(definition => definition.ModifiedAtUtc);

        builder.HasMany(definition => definition.Steps)
            .WithOne()
            .HasForeignKey(step => step.WorkflowDefinitionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(definition => definition.Steps)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
