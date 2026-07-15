using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Payroll.PayrollGroups;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Application.Payroll.PayrollGroups.Commands.CreatePayrollGroup;
using SMIT.HR.Application.Payroll.PayrollGroups.Commands.DeactivatePayrollGroup;
using SMIT.HR.Application.Payroll.PayrollGroups.Commands.UpdatePayrollGroup;
using SMIT.HR.Application.Payroll.PayrollGroups.Queries.GetPayrollGroupById;
using SMIT.HR.Application.Payroll.PayrollGroups.Queries.GetPayrollGroups;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/payroll/groups")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class PayrollGroupsController : ControllerBase
{
    private readonly ISender _sender;

    public PayrollGroupsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PayrollGroupDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<PayrollGroupDto>>> GetGroups(
        [FromQuery] GetPayrollGroupsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetPayrollGroupsQuery(
                request.PageNumber,
                request.PageSize,
                request.Search,
                request.IncludeInactive),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PayrollGroupDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PayrollGroupDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var group = await _sender.Send(new GetPayrollGroupByIdQuery(id), cancellationToken);
        return Ok(group);
    }

    [HttpPost]
    [ProducesResponseType(typeof(PayrollGroupDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PayrollGroupDto>> Create(
        [FromBody] CreatePayrollGroupRequest request,
        CancellationToken cancellationToken)
    {
        var group = await _sender.Send(
            new CreatePayrollGroupCommand(
                request.Code,
                request.NameEnglish,
                request.NameArabic,
                request.Description),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = group.Id }, group);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(PayrollGroupDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PayrollGroupDto>> Update(
        Guid id,
        [FromBody] UpdatePayrollGroupRequest request,
        CancellationToken cancellationToken)
    {
        var group = await _sender.Send(
            new UpdatePayrollGroupCommand(
                id,
                request.Code,
                request.NameEnglish,
                request.NameArabic,
                request.Description,
                request.IsActive),
            cancellationToken);

        return Ok(group);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeactivatePayrollGroupCommand(id), cancellationToken);
        return NoContent();
    }
}
