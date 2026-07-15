using SMIT.HR.Domain.Approvals.Enums;

namespace SMIT.HR.API.Contracts.Approvals;

public sealed class ApprovalWorkflowStepRequest
{
    public int StepOrder { get; init; }

    public string Name { get; init; } = string.Empty;

    public ApproverType ApproverType { get; init; }

    public string? ApproverRole { get; init; }

    public Guid? SpecificApproverEmployeeId { get; init; }

    public bool IsRequired { get; init; } = true;

    public bool IsActive { get; init; } = true;
}
