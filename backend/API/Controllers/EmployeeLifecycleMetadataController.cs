using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.EmployeeLifecycle;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Application.Employees.Dtos;
using SMIT.HR.Application.Employees.Lifecycle.Commands.UpdateEmployeeLifecycleMetadata;
using SMIT.HR.Application.Employees.Lifecycle.Queries.GetEmployeeLifecycleMetadata;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/employees/{employeeId:guid}/lifecycle")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class EmployeeLifecycleMetadataController : ControllerBase
{
    private readonly ISender _sender;

    public EmployeeLifecycleMetadataController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(EmployeeLifecycleMetadataDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeLifecycleMetadataDto>> Get(
        Guid employeeId,
        CancellationToken cancellationToken)
    {
        var metadata = await _sender.Send(new GetEmployeeLifecycleMetadataQuery(employeeId), cancellationToken);
        return Ok(metadata);
    }

    [HttpPut]
    [ProducesResponseType(typeof(EmployeeLifecycleMetadataDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeLifecycleMetadataDto>> Upsert(
        Guid employeeId,
        [FromBody] UpdateEmployeeLifecycleMetadataRequest request,
        CancellationToken cancellationToken)
    {
        var metadata = await _sender.Send(
            new UpdateEmployeeLifecycleMetadataCommand(
                employeeId,
                request.OnboardingStatus,
                request.OffboardingStatus,
                request.IsProbationTrackingEnabled,
                request.ProbationStartDate,
                request.ProbationEndDate,
                request.ProbationReviewDueDate,
                request.IsContractExpiryTrackingEnabled,
                request.ContractExpiryNotificationDays,
                request.IsDocumentExpiryTrackingEnabled,
                request.DocumentExpiryNotificationDays,
                request.Notes),
            cancellationToken);

        return Ok(metadata);
    }
}
