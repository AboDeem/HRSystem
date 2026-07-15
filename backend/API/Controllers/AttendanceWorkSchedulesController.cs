using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Attendance.WorkSchedules;
using SMIT.HR.Application.Attendance.Dtos;
using SMIT.HR.Application.Attendance.WorkSchedules.Commands.CreateWorkSchedule;
using SMIT.HR.Application.Attendance.WorkSchedules.Queries.GetWorkScheduleById;
using SMIT.HR.Application.Attendance.WorkSchedules.Queries.GetWorkSchedules;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/attendance/work-schedules")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class AttendanceWorkSchedulesController : ControllerBase
{
    private readonly ISender _sender;

    public AttendanceWorkSchedulesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<WorkScheduleDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<WorkScheduleDto>>> GetSchedules(
        [FromQuery] GetWorkSchedulesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetWorkSchedulesQuery(
                request.PageNumber,
                request.PageSize,
                request.Search,
                request.IncludeInactive),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(WorkScheduleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkScheduleDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var schedule = await _sender.Send(new GetWorkScheduleByIdQuery(id), cancellationToken);
        return Ok(schedule);
    }

    [HttpPost]
    [ProducesResponseType(typeof(WorkScheduleDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<WorkScheduleDto>> Create(
        [FromBody] CreateWorkScheduleRequest request,
        CancellationToken cancellationToken)
    {
        var schedule = await _sender.Send(
            new CreateWorkScheduleCommand(
                request.Code,
                request.NameEnglish,
                request.NameArabic,
                request.ShiftId,
                request.ExpectedDailyHours,
                request.IsFlexible,
                request.EffectiveFrom,
                request.EffectiveTo,
                request.Description,
                request.RestDays),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = schedule.Id }, schedule);
    }
}
