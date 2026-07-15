namespace SMIT.HR.Application.Approvals.Common;

public sealed record ApprovalWorkflowDefinitionFilter(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    bool IncludeInactive = false);
