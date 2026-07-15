using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Leave.LeaveTypes;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Application.Leave.Dtos;
using SMIT.HR.Application.Leave.LeaveTypes.Commands.CreateLeaveType;
using SMIT.HR.Application.Leave.LeaveTypes.Queries.GetLeaveTypeById;
using SMIT.HR.Application.Leave.LeaveTypes.Queries.GetLeaveTypes;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/leave/types")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class LeaveTypesController : ControllerBase
{
    private readonly ISender _sender;

    public LeaveTypesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<LeaveTypeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<LeaveTypeDto>>> GetLeaveTypes(
        [FromQuery] GetLeaveTypesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetLeaveTypesQuery(request.PageNumber, request.PageSize, request.Search, request.Category, request.IncludeInactive),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(LeaveTypeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LeaveTypeDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var leaveType = await _sender.Send(new GetLeaveTypeByIdQuery(id), cancellationToken);
        return Ok(leaveType);
    }

    [HttpPost]
    [ProducesResponseType(typeof(LeaveTypeDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LeaveTypeDto>> Create(
        [FromBody] CreateLeaveTypeRequest request,
        CancellationToken cancellationToken)
    {
        var leaveType = await _sender.Send(
            new CreateLeaveTypeCommand(
                request.Code,
                request.NameEnglish,
                request.NameArabic,
                request.Category,
                request.IsPaid,
                request.RequiresBalance,
                request.AllowNegativeBalance,
                request.MaxNegativeBalanceDays,
                request.Description),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = leaveType.Id }, leaveType);
    }
}
