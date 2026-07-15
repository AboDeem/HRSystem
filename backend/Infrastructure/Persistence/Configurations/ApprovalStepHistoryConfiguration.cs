using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Approvals;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class ApprovalStepHistoryConfiguration : IEntityTypeConfiguration<ApprovalStepHistory>
{
    public void Configure(EntityTypeBuilder<ApprovalStepHistory> builder)
    {
        builder.ToTable("ApprovalStepHistory");

        builder.HasKey(history => history.Id);

        builder.Property(history => history.WorkflowDefinitionId)
            .IsRequired();

        builder.Property(history => history.RequestId)
            .IsRequired();

        builder.Property(history => history.RequestType)
            .HasMaxLength(80)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(history => history.StepOrder)
            .IsRequired();

        builder.Property(history => history.StepName)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(history => history.ApproverType)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(history => history.ApproverRole)
            .HasMaxLength(100);

        builder.Property(history => history.ApproverEmployeeId);

        builder.Property(history => history.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(history => history.ActionedByEmployeeId);

        builder.Property(history => history.ActionedAtUtc);

        builder.Property(history => history.Notes)
            .HasMaxLength(1000);

        builder.Property(history => history.CreatedAtUtc)
            .IsRequired();

        builder.Property(history => history.ModifiedAtUtc);

        builder.HasIndex(history => new { history.RequestType, history.RequestId });

        builder.HasIndex(history => history.WorkflowDefinitionId);

        builder.HasOne<ApprovalWorkflowDefinition>()
            .WithMany()
            .HasForeignKey(history => history.WorkflowDefinitionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<SMIT.HR.Domain.Employees.Employee>()
            .WithMany()
            .HasForeignKey(history => history.ApproverEmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<SMIT.HR.Domain.Employees.Employee>()
            .WithMany()
            .HasForeignKey(history => history.ActionedByEmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
