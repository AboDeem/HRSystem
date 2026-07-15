namespace SMIT.HR.Application.Approvals.Dtos;

public sealed record ApprovalWorkflowDefinitionDto(
    Guid Id,
    string Code,
    string NameEnglish,
    string NameArabic,
    string? Description,
    bool RequiresApproval,
    bool IsActive,
    IReadOnlyCollection<ApprovalWorkflowStepDefinitionDto> Steps,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
