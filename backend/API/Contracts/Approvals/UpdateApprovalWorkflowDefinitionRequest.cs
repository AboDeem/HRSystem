namespace SMIT.HR.API.Contracts.Approvals;

public sealed class UpdateApprovalWorkflowDefinitionRequest
{
    public string Code { get; init; } = string.Empty;

    public string NameEnglish { get; init; } = string.Empty;

    public string NameArabic { get; init; } = string.Empty;

    public string? Description { get; init; }

    public bool RequiresApproval { get; init; } = true;

    public bool IsActive { get; init; } = true;

    public IReadOnlyCollection<ApprovalWorkflowStepRequest> Steps { get; init; } = [];
}
