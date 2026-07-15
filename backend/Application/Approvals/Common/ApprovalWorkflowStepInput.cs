using SMIT.HR.Domain.Approvals.Enums;

namespace SMIT.HR.Application.Approvals.Common;

public sealed record ApprovalWorkflowStepInput(
    int StepOrder,
    string Name,
    ApproverType ApproverType,
    string? ApproverRole,
    Guid? SpecificApproverEmployeeId,
    bool IsRequired,
    bool IsActive);
