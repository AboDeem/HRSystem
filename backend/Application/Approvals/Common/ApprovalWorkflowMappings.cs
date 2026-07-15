using SMIT.HR.Application.Approvals.Dtos;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Domain.Approvals;

namespace SMIT.HR.Application.Approvals.Common;

internal static class ApprovalWorkflowMappings
{
    public static ApprovalWorkflowDefinitionDto ToDto(this ApprovalWorkflowDefinition definition)
    {
        return new ApprovalWorkflowDefinitionDto(
            definition.Id,
            definition.Code,
            definition.NameEnglish,
            definition.NameArabic,
            definition.Description,
            definition.RequiresApproval,
            definition.IsActive,
            definition.Steps.OrderBy(step => step.StepOrder).Select(ToDto).ToArray(),
            definition.CreatedAtUtc,
            definition.ModifiedAtUtc);
    }

    public static ApprovalWorkflowStepDefinitionDto ToDto(this ApprovalWorkflowStepDefinition step)
    {
        return new ApprovalWorkflowStepDefinitionDto(
            step.Id,
            step.WorkflowDefinitionId,
            step.StepOrder,
            step.Name,
            step.ApproverType,
            step.ApproverRole,
            step.SpecificApproverEmployeeId,
            step.IsRequired,
            step.IsActive,
            step.CreatedAtUtc,
            step.ModifiedAtUtc);
    }

    public static PagedResult<ApprovalWorkflowDefinitionDto> ToDtoResult(
        this PagedResult<ApprovalWorkflowDefinition> definitions)
    {
        return new PagedResult<ApprovalWorkflowDefinitionDto>(
            definitions.Items.Select(ToDto).ToArray(),
            definitions.TotalCount,
            definitions.PageNumber,
            definitions.PageSize);
    }
}
