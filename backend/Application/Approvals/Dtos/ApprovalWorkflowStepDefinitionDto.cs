using SMIT.HR.Domain.Approvals.Enums;

namespace SMIT.HR.Application.Approvals.Dtos;

public sealed record ApprovalWorkflowStepDefinitionDto(
    Guid Id,
    Guid WorkflowDefinitionId,
    int StepOrder,
    string Name,
    ApproverType ApproverType,
    string? ApproverRole,
    Guid? SpecificApproverEmployeeId,
    bool IsRequired,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
