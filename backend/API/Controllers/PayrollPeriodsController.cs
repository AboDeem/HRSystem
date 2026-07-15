using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Payroll.PayrollPeriods;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Application.Payroll.PayrollPeriods.Commands.CreatePayrollPeriod;
using SMIT.HR.Application.Payroll.PayrollPeriods.Queries.GetPayrollPeriodById;
using SMIT.HR.Application.Payroll.PayrollPeriods.Queries.GetPayrollPeriods;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/payroll/periods")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class PayrollPeriodsController : ControllerBase
{
    private readonly ISender _sender;

    public PayrollPeriodsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PayrollPeriodDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<PayrollPeriodDto>>> GetPeriods(
        [FromQuery] GetPayrollPeriodsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetPayrollPeriodsQuery(request.PageNumber, request.PageSize, request.Search, request.Status),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PayrollPeriodDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PayrollPeriodDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var period = await _sender.Send(new GetPayrollPeriodByIdQuery(id), cancellationToken);
        return Ok(period);
    }

    [HttpPost]
    [ProducesResponseType(typeof(PayrollPeriodDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PayrollPeriodDto>> Create(
        [FromBody] CreatePayrollPeriodRequest request,
        CancellationToken cancellationToken)
    {
        var period = await _sender.Send(
            new CreatePayrollPeriodCommand(
                request.Code,
                request.Name,
                request.StartDate,
                request.EndDate),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = period.Id }, period);
    }
}
