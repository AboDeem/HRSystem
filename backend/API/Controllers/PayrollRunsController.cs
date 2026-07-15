using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Payroll.PayrollRuns;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Application.Payroll.PayrollRuns.Commands.CalculatePayrollRun;
using SMIT.HR.Application.Payroll.PayrollRuns.Commands.CreatePayrollRun;
using SMIT.HR.Application.Payroll.PayrollRuns.Commands.FinalizePayrollRun;
using SMIT.HR.Application.Payroll.Payslips.Commands.GeneratePayslips;
using SMIT.HR.Application.Payroll.PayrollRuns.Queries.GetPayrollRunById;
using SMIT.HR.Application.Payroll.PayrollRuns.Queries.GetPayrollRunEmployees;
using SMIT.HR.Application.Payroll.PayrollRuns.Queries.GetPayrollRunLines;
using SMIT.HR.Application.Payroll.PayrollRuns.Queries.GetPayrollRuns;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/payroll/runs")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class PayrollRunsController : ControllerBase
{
    private readonly ISender _sender;

    public PayrollRunsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PayrollRunDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<PayrollRunDto>>> GetRuns(
        [FromQuery] GetPayrollRunsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetPayrollRunsQuery(
                request.PageNumber,
                request.PageSize,
                request.PayrollPeriodId,
                request.PayrollGroupId,
                request.Status),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PayrollRunDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PayrollRunDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var run = await _sender.Send(new GetPayrollRunByIdQuery(id), cancellationToken);
        return Ok(run);
    }

    [HttpPost]
    [ProducesResponseType(typeof(PayrollRunDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PayrollRunDto>> Create(
        [FromBody] CreatePayrollRunRequest request,
        CancellationToken cancellationToken)
    {
        var run = await _sender.Send(
            new CreatePayrollRunCommand(request.PayrollPeriodId, request.PayrollGroupId, request.Notes),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = run.Id }, run);
    }

    [HttpPost("{id:guid}/calculate")]
    [ProducesResponseType(typeof(PayrollRunDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PayrollRunDto>> Calculate(Guid id, CancellationToken cancellationToken)
    {
        var run = await _sender.Send(new CalculatePayrollRunCommand(id), cancellationToken);
        return Ok(run);
    }

    [HttpPost("{id:guid}/finalize")]
    [ProducesResponseType(typeof(PayrollRunDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PayrollRunDto>> FinalizeRun(Guid id, CancellationToken cancellationToken)
    {
        var run = await _sender.Send(new FinalizePayrollRunCommand(id), cancellationToken);
        return Ok(run);
    }

    [HttpPost("{id:guid}/payslips/generate")]
    [ProducesResponseType(typeof(PayslipGenerationResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PayslipGenerationResultDto>> GeneratePayslips(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GeneratePayslipsCommand(id), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}/employees")]
    [ProducesResponseType(typeof(PagedResult<PayrollRunEmployeeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResult<PayrollRunEmployeeDto>>> GetEmployeeResults(
        Guid id,
        [FromQuery] GetPayrollRunEmployeesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetPayrollRunEmployeesQuery(id, request.PageNumber, request.PageSize, request.EmployeeId),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}/lines")]
    [ProducesResponseType(typeof(PagedResult<PayrollRunLineDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResult<PayrollRunLineDto>>> GetLineSnapshots(
        Guid id,
        [FromQuery] GetPayrollRunLinesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetPayrollRunLinesQuery(id, request.PageNumber, request.PageSize, request.EmployeeId),
            cancellationToken);

        return Ok(result);
    }
}
