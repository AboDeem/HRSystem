using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Leave.LeaveBalances;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Application.Leave.Dtos;
using SMIT.HR.Application.Leave.LeaveBalances.Commands.CreateLeaveBalance;
using SMIT.HR.Application.Leave.LeaveBalances.Queries.GetLeaveBalanceById;
using SMIT.HR.Application.Leave.LeaveBalances.Queries.GetLeaveBalances;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/leave/balances")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class LeaveBalancesController : ControllerBase
{
    private readonly ISender _sender;

    public LeaveBalancesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<LeaveBalanceDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<LeaveBalanceDto>>> GetLeaveBalances(
        [FromQuery] GetLeaveBalancesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetLeaveBalancesQuery(request.PageNumber, request.PageSize, request.EmployeeId, request.LeaveTypeId, request.Year),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(LeaveBalanceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LeaveBalanceDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var balance = await _sender.Send(new GetLeaveBalanceByIdQuery(id), cancellationToken);
        return Ok(balance);
    }

    [HttpPost]
    [ProducesResponseType(typeof(LeaveBalanceDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LeaveBalanceDto>> Create(
        [FromBody] CreateLeaveBalanceRequest request,
        CancellationToken cancellationToken)
    {
        var balance = await _sender.Send(
            new CreateLeaveBalanceCommand(
                request.EmployeeId,
                request.LeaveTypeId,
                request.Year,
                request.OpeningBalanceDays,
                request.AccruedBalanceDays,
                request.UsedBalanceDays,
                request.AdjustmentBalanceDays),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = balance.Id }, balance);
    }
}
