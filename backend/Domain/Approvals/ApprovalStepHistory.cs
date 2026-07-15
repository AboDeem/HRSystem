using SMIT.HR.Domain.Approvals.Enums;
using SMIT.HR.Domain.Common;

namespace SMIT.HR.Domain.Approvals;

public sealed class ApprovalStepHistory : AuditableEntity
{
    private ApprovalStepHistory()
    {
    }

    private ApprovalStepHistory(
        Guid workflowDefinitionId,
        Guid requestId,
        string requestType,
        int stepOrder,
        string stepName,
        ApproverType approverType,
        string? approverRole,
        Guid? approverEmployeeId,
        ApprovalStepStatus status,
        Guid? actionedByEmployeeId,
        DateTime? actionedAtUtc,
        string? notes)
    {
        WorkflowDefinitionId = workflowDefinitionId;
        RequestId = requestId;
        RequestType = NormalizeCode(requestType);
        StepOrder = stepOrder;
        StepName = NormalizeDisplayValue(stepName);
        ApproverType = approverType;
        ApproverRole = NormalizeOptionalDisplayValue(approverRole);
        ApproverEmployeeId = approverEmployeeId;
        Status = status;
        ActionedByEmployeeId = actionedByEmployeeId;
        ActionedAtUtc = actionedAtUtc;
        Notes = NormalizeOptionalDisplayValue(notes);
    }

    public Guid WorkflowDefinitionId { get; private set; }

    public Guid RequestId { get; private set; }

    public string RequestType { get; private set; } = string.Empty;

    public int StepOrder { get; private set; }

    public string StepName { get; private set; } = string.Empty;

    public ApproverType ApproverType { get; private set; }

    public string? ApproverRole { get; private set; }

    public Guid? ApproverEmployeeId { get; private set; }

    public ApprovalStepStatus Status { get; private set; }

    public Guid? ActionedByEmployeeId { get; private set; }

    public DateTime? ActionedAtUtc { get; private set; }

    public string? Notes { get; private set; }

    public static ApprovalStepHistory Create(
        Guid workflowDefinitionId,
        Guid requestId,
        string requestType,
        int stepOrder,
        string stepName,
        ApproverType approverType,
        string? approverRole,
        Guid? approverEmployeeId,
        ApprovalStepStatus status,
        Guid? actionedByEmployeeId,
        DateTime? actionedAtUtc,
        string? notes)
    {
        if (workflowDefinitionId == Guid.Empty)
        {
            throw new ArgumentException("Workflow definition id is required.", nameof(workflowDefinitionId));
        }

        if (requestId == Guid.Empty)
        {
            throw new ArgumentException("Request id is required.", nameof(requestId));
        }

        if (stepOrder <= 0)
        {
            throw new ArgumentException("Approval step order must be greater than zero.", nameof(stepOrder));
        }

        return new ApprovalStepHistory(
            workflowDefinitionId,
            requestId,
            requestType,
            stepOrder,
            stepName,
            approverType,
            approverRole,
            approverEmployeeId,
            status,
            actionedByEmployeeId,
            actionedAtUtc,
            notes);
    }

    private static string NormalizeCode(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", nameof(value));
        }

        return value.Trim().ToUpperInvariant();
    }

    private static string NormalizeDisplayValue(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", nameof(value));
        }

        return value.Trim();
    }

    private static string? NormalizeOptionalDisplayValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
