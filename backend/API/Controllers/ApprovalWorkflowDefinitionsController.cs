using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Approvals;
using SMIT.HR.Application.Approvals.Common;
using SMIT.HR.Application.Approvals.Dtos;
using SMIT.HR.Application.Approvals.WorkflowDefinitions.Commands.CreateApprovalWorkflowDefinition;
using SMIT.HR.Application.Approvals.WorkflowDefinitions.Commands.DeactivateApprovalWorkflowDefinition;
using SMIT.HR.Application.Approvals.WorkflowDefinitions.Commands.UpdateApprovalWorkflowDefinition;
using SMIT.HR.Application.Approvals.WorkflowDefinitions.Queries.GetApprovalWorkflowDefinitionById;
using SMIT.HR.Application.Approvals.WorkflowDefinitions.Queries.GetApprovalWorkflowDefinitions;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/approvals/workflow-definitions")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class ApprovalWorkflowDefinitionsController : ControllerBase
{
    private readonly ISender _sender;

    public ApprovalWorkflowDefinitionsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ApprovalWorkflowDefinitionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<ApprovalWorkflowDefinitionDto>>> GetDefinitions(
        [FromQuery] GetApprovalWorkflowDefinitionsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetApprovalWorkflowDefinitionsQuery(
                request.PageNumber,
                request.PageSize,
                request.Search,
                request.IncludeInactive),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApprovalWorkflowDefinitionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApprovalWorkflowDefinitionDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var definition = await _sender.Send(new GetApprovalWorkflowDefinitionByIdQuery(id), cancellationToken);
        return Ok(definition);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApprovalWorkflowDefinitionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApprovalWorkflowDefinitionDto>> Create(
        [FromBody] CreateApprovalWorkflowDefinitionRequest request,
        CancellationToken cancellationToken)
    {
        var definition = await _sender.Send(
            new CreateApprovalWorkflowDefinitionCommand(
                request.Code,
                request.NameEnglish,
                request.NameArabic,
                request.Description,
                request.RequiresApproval,
                MapSteps(request.Steps)),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = definition.Id }, definition);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApprovalWorkflowDefinitionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApprovalWorkflowDefinitionDto>> Update(
        Guid id,
        [FromBody] UpdateApprovalWorkflowDefinitionRequest request,
        CancellationToken cancellationToken)
    {
        var definition = await _sender.Send(
            new UpdateApprovalWorkflowDefinitionCommand(
                id,
                request.Code,
                request.NameEnglish,
                request.NameArabic,
                request.Description,
                request.RequiresApproval,
                request.IsActive,
                MapSteps(request.Steps)),
            cancellationToken);

        return Ok(definition);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeactivateApprovalWorkflowDefinitionCommand(id), cancellationToken);
        return NoContent();
    }

    private static IReadOnlyCollection<ApprovalWorkflowStepInput> MapSteps(
        IReadOnlyCollection<ApprovalWorkflowStepRequest> steps)
    {
        return steps
            .Select(step => new ApprovalWorkflowStepInput(
                step.StepOrder,
                step.Name,
                step.ApproverType,
                step.ApproverRole,
                step.SpecificApproverEmployeeId,
                step.IsRequired,
                step.IsActive))
            .ToArray();
    }
}
