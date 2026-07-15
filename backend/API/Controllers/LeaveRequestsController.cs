using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Leave.LeaveRequests;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Application.Leave.Dtos;
using SMIT.HR.Application.Leave.LeaveRequests.Commands.CreateLeaveRequest;
using SMIT.HR.Application.Leave.LeaveRequests.Queries.GetLeaveRequestById;
using SMIT.HR.Application.Leave.LeaveRequests.Queries.GetLeaveRequests;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/leave/requests")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class LeaveRequestsController : ControllerBase
{
    private readonly ISender _sender;

    public LeaveRequestsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<LeaveRequestDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<LeaveRequestDto>>> GetLeaveRequests(
        [FromQuery] GetLeaveRequestsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetLeaveRequestsQuery(request.PageNumber, request.PageSize, request.EmployeeId, request.LeaveTypeId, request.Status),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(LeaveRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LeaveRequestDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var leaveRequest = await _sender.Send(new GetLeaveRequestByIdQuery(id), cancellationToken);
        return Ok(leaveRequest);
    }

    [HttpPost]
    [ProducesResponseType(typeof(LeaveRequestDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LeaveRequestDto>> Create(
        [FromBody] CreateLeaveRequestRequest request,
        CancellationToken cancellationToken)
    {
        var leaveRequest = await _sender.Send(
            new CreateLeaveRequestCommand(
                request.EmployeeId,
                request.LeaveTypeId,
                request.StartDate,
                request.EndDate,
                request.TotalDays,
                request.Notes),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = leaveRequest.Id }, leaveRequest);
    }
}
