using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Attendance.Records;
using SMIT.HR.Application.Attendance.Dtos;
using SMIT.HR.Application.Attendance.Records.Commands.CreateAttendanceRecord;
using SMIT.HR.Application.Attendance.Records.Queries.GetAttendanceRecordById;
using SMIT.HR.Application.Attendance.Records.Queries.GetAttendanceRecords;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/attendance/records")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class AttendanceRecordsController : ControllerBase
{
    private readonly ISender _sender;

    public AttendanceRecordsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<AttendanceRecordDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<AttendanceRecordDto>>> GetRecords(
        [FromQuery] GetAttendanceRecordsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetAttendanceRecordsQuery(
                request.PageNumber,
                request.PageSize,
                request.EmployeeId,
                request.WorkDateFrom,
                request.WorkDateTo),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AttendanceRecordDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AttendanceRecordDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var record = await _sender.Send(new GetAttendanceRecordByIdQuery(id), cancellationToken);
        return Ok(record);
    }

    [HttpPost]
    [ProducesResponseType(typeof(AttendanceRecordDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AttendanceRecordDto>> Create(
        [FromBody] CreateAttendanceRecordRequest request,
        CancellationToken cancellationToken)
    {
        var record = await _sender.Send(
            new CreateAttendanceRecordCommand(
                request.EmployeeId,
                request.WorkDate,
                request.CheckInTime,
                request.CheckOutTime,
                request.SourceType,
                request.Status,
                request.ShiftId,
                request.WorkScheduleId,
                request.SourceReference,
                request.OvertimeMinutes,
                request.Notes),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = record.Id }, record);
    }
}
