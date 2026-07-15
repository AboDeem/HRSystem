using SMIT.HR.Domain.Approvals.Enums;
using SMIT.HR.Domain.Common;

namespace SMIT.HR.Domain.Approvals;

public sealed class ApprovalWorkflowStepDefinition : AuditableEntity
{
    private ApprovalWorkflowStepDefinition()
    {
    }

    private ApprovalWorkflowStepDefinition(
        Guid workflowDefinitionId,
        int stepOrder,
        string name,
        ApproverType approverType,
        string? approverRole,
        Guid? specificApproverEmployeeId,
        bool isRequired,
        bool isActive)
    {
        WorkflowDefinitionId = workflowDefinitionId;
        UpdateDetails(stepOrder, name, approverType, approverRole, specificApproverEmployeeId, isRequired, isActive);
    }

    public Guid WorkflowDefinitionId { get; private set; }

    public int StepOrder { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public ApproverType ApproverType { get; private set; }

    public string? ApproverRole { get; private set; }

    public Guid? SpecificApproverEmployeeId { get; private set; }

    public bool IsRequired { get; private set; }

    public bool IsActive { get; private set; }

    public static ApprovalWorkflowStepDefinition Create(
        Guid workflowDefinitionId,
        int stepOrder,
        string name,
        ApproverType approverType,
        string? approverRole,
        Guid? specificApproverEmployeeId,
        bool isRequired,
        bool isActive)
    {
        if (workflowDefinitionId == Guid.Empty)
        {
            throw new ArgumentException("Workflow definition id is required.", nameof(workflowDefinitionId));
        }

        return new ApprovalWorkflowStepDefinition(
            workflowDefinitionId,
            stepOrder,
            name,
            approverType,
            approverRole,
            specificApproverEmployeeId,
            isRequired,
            isActive);
    }

    public void UpdateDetails(
        int stepOrder,
        string name,
        ApproverType approverType,
        string? approverRole,
        Guid? specificApproverEmployeeId,
        bool isRequired,
        bool isActive)
    {
        ValidateStepOrder(stepOrder);
        ValidateApprover(approverType, approverRole, specificApproverEmployeeId);

        StepOrder = stepOrder;
        Name = NormalizeDisplayValue(name);
        ApproverType = approverType;
        ApproverRole = NormalizeApproverRole(approverType, approverRole);
        SpecificApproverEmployeeId = approverType == ApproverType.SpecificEmployee
            ? specificApproverEmployeeId
            : null;
        IsRequired = isRequired;
        IsActive = isActive;
    }

    private static void ValidateStepOrder(int stepOrder)
    {
        if (stepOrder <= 0)
        {
            throw new ArgumentException("Approval step order must be greater than zero.", nameof(stepOrder));
        }
    }

    private static void ValidateApprover(
        ApproverType approverType,
        string? approverRole,
        Guid? specificApproverEmployeeId)
    {
        if (approverType == ApproverType.Role && string.IsNullOrWhiteSpace(approverRole))
        {
            throw new ArgumentException("Approver role is required for role-based approval steps.", nameof(approverRole));
        }

        if (approverType == ApproverType.SpecificEmployee
            && (!specificApproverEmployeeId.HasValue || specificApproverEmployeeId.Value == Guid.Empty))
        {
            throw new ArgumentException(
                "Specific approver employee id is required for employee-based approval steps.",
                nameof(specificApproverEmployeeId));
        }
    }

    private static string NormalizeDisplayValue(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", nameof(value));
        }

        return value.Trim();
    }

    private static string? NormalizeApproverRole(ApproverType approverType, string? value)
    {
        return approverType == ApproverType.Role ? value?.Trim() : null;
    }
}
