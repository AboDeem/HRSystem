using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Leave.Holidays;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Application.Leave.Dtos;
using SMIT.HR.Application.Leave.Holidays.Commands.CreateHoliday;
using SMIT.HR.Application.Leave.Holidays.Queries.GetHolidayById;
using SMIT.HR.Application.Leave.Holidays.Queries.GetHolidays;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/leave/holidays")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class HolidaysController : ControllerBase
{
    private readonly ISender _sender;

    public HolidaysController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<HolidayDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<HolidayDto>>> GetHolidays(
        [FromQuery] GetHolidaysRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetHolidaysQuery(request.PageNumber, request.PageSize, request.Search, request.Year, request.IncludeInactive),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(HolidayDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HolidayDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var holiday = await _sender.Send(new GetHolidayByIdQuery(id), cancellationToken);
        return Ok(holiday);
    }

    [HttpPost]
    [ProducesResponseType(typeof(HolidayDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<HolidayDto>> Create(
        [FromBody] CreateHolidayRequest request,
        CancellationToken cancellationToken)
    {
        var holiday = await _sender.Send(
            new CreateHolidayCommand(
                request.Code,
                request.NameEnglish,
                request.NameArabic,
                request.Date,
                request.Description),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = holiday.Id }, holiday);
    }
}
