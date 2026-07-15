using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Approvals;
using SMIT.HR.Domain.Approvals.Enums;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class ApprovalWorkflowStepDefinitionConfiguration
    : IEntityTypeConfiguration<ApprovalWorkflowStepDefinition>
{
    public void Configure(EntityTypeBuilder<ApprovalWorkflowStepDefinition> builder)
    {
        builder.ToTable(
            "ApprovalWorkflowStepDefinitions",
            table => table.HasCheckConstraint(
                "CK_ApprovalWorkflowStepDefinitions_RoleApprover",
                $"ApproverType <> '{ApproverType.Role}' OR ApproverRole IS NOT NULL"));

        builder.HasKey(step => step.Id);

        builder.Property(step => step.WorkflowDefinitionId)
            .IsRequired();

        builder.Property(step => step.StepOrder)
            .IsRequired();

        builder.Property(step => step.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(step => step.ApproverType)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(step => step.ApproverRole)
            .HasMaxLength(100)
            .IsRequired(false);

        builder.Property(step => step.SpecificApproverEmployeeId);

        builder.Property(step => step.IsRequired)
            .IsRequired();

        builder.Property(step => step.IsActive)
            .IsRequired();

        builder.Property(step => step.CreatedAtUtc)
            .IsRequired();

        builder.Property(step => step.ModifiedAtUtc);

        builder.HasIndex(step => new { step.WorkflowDefinitionId, step.StepOrder })
            .IsUnique();

        builder.HasOne<SMIT.HR.Domain.Employees.Employee>()
            .WithMany()
            .HasForeignKey(step => step.SpecificApproverEmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}
