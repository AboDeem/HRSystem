using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Attendance.Shifts;
using SMIT.HR.Application.Attendance.Dtos;
using SMIT.HR.Application.Attendance.Shifts.Commands.CreateShift;
using SMIT.HR.Application.Attendance.Shifts.Queries.GetShiftById;
using SMIT.HR.Application.Attendance.Shifts.Queries.GetShifts;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/attendance/shifts")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class AttendanceShiftsController : ControllerBase
{
    private readonly ISender _sender;

    public AttendanceShiftsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ShiftDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<ShiftDto>>> GetShifts(
        [FromQuery] GetShiftsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetShiftsQuery(
                request.PageNumber,
                request.PageSize,
                request.Search,
                request.IncludeInactive),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ShiftDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ShiftDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var shift = await _sender.Send(new GetShiftByIdQuery(id), cancellationToken);
        return Ok(shift);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ShiftDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ShiftDto>> Create(
        [FromBody] CreateShiftRequest request,
        CancellationToken cancellationToken)
    {
        var shift = await _sender.Send(
            new CreateShiftCommand(
                request.Code,
                request.NameEnglish,
                request.NameArabic,
                request.StartTime,
                request.EndTime,
                request.BreakMinutes,
                request.GracePeriodMinutes,
                request.IsFlexible,
                request.Description),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = shift.Id }, shift);
    }
}
