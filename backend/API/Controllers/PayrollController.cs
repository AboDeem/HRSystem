using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Payroll;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Application.Payroll.Queries.CalculateGosi;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/payroll")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class PayrollController : ControllerBase
{
    private readonly ISender _sender;

    public PayrollController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("gosi/calculate")]
    [ProducesResponseType(typeof(GosiCalculationResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<GosiCalculationResultDto>> CalculateGosi(
        [FromBody] CalculateGosiRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CalculateGosiQuery(
                request.BasicSalary,
                request.HousingAllowance,
                request.OtherAllowances,
                request.IsSaudiNational,
                request.IsGosiEligible),
            cancellationToken);

        return Ok(result);
    }
}
