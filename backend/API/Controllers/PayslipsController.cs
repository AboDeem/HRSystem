using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Payroll.Payslips;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Application.Payroll.Payslips.Queries.GetPayslipById;
using SMIT.HR.Application.Payroll.Payslips.Queries.GetPayslips;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/payroll/payslips")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class PayslipsController : ControllerBase
{
    private readonly ISender _sender;

    public PayslipsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PayslipDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<PayslipDto>>> GetPayslips(
        [FromQuery] GetPayslipsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetPayslipsQuery(
                request.PageNumber,
                request.PageSize,
                request.PayrollRunId,
                request.EmployeeId),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PayslipDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PayslipDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var payslip = await _sender.Send(new GetPayslipByIdQuery(id), cancellationToken);
        return Ok(payslip);
    }
}
