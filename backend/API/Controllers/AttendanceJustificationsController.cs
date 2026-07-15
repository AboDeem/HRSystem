using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Attendance.Justifications;
using SMIT.HR.Application.Attendance.Dtos;
using SMIT.HR.Application.Attendance.Justifications.Commands.CreateAttendanceJustification;
using SMIT.HR.Application.Attendance.Justifications.Queries.GetAttendanceJustificationById;
using SMIT.HR.Application.Attendance.Justifications.Queries.GetAttendanceJustifications;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/attendance/justifications")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class AttendanceJustificationsController : ControllerBase
{
    private readonly ISender _sender;

    public AttendanceJustificationsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<AttendanceJustificationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<AttendanceJustificationDto>>> GetJustifications(
        [FromQuery] GetAttendanceJustificationsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetAttendanceJustificationsQuery(
                request.PageNumber,
                request.PageSize,
                request.EmployeeId,
                request.WorkDateFrom,
                request.WorkDateTo),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AttendanceJustificationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AttendanceJustificationDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var justification = await _sender.Send(new GetAttendanceJustificationByIdQuery(id), cancellationToken);
        return Ok(justification);
    }

    [HttpPost]
    [ProducesResponseType(typeof(AttendanceJustificationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AttendanceJustificationDto>> Create(
        [FromBody] CreateAttendanceJustificationRequest request,
        CancellationToken cancellationToken)
    {
        var justification = await _sender.Send(
            new CreateAttendanceJustificationCommand(
                request.EmployeeId,
                request.AttendanceRecordId,
                request.WorkDate,
                request.JustificationType,
                request.Reason,
                request.Notes),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = justification.Id }, justification);
    }
}
