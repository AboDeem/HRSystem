using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Payroll.EmployeeSalaryPackages;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Application.Payroll.EmployeeSalaryPackages.Commands.CreateEmployeeSalaryPackage;
using SMIT.HR.Application.Payroll.EmployeeSalaryPackages.Commands.DeactivateEmployeeSalaryPackage;
using SMIT.HR.Application.Payroll.EmployeeSalaryPackages.Commands.UpdateEmployeeSalaryPackage;
using SMIT.HR.Application.Payroll.EmployeeSalaryPackages.Queries.GetEmployeeSalaryPackageById;
using SMIT.HR.Application.Payroll.EmployeeSalaryPackages.Queries.GetEmployeeSalaryPackages;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/payroll/employee-salary-packages")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class EmployeeSalaryPackagesController : ControllerBase
{
    private readonly ISender _sender;

    public EmployeeSalaryPackagesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<EmployeeSalaryPackageDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<EmployeeSalaryPackageDto>>> GetPackages(
        [FromQuery] GetEmployeeSalaryPackagesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetEmployeeSalaryPackagesQuery(
                request.PageNumber,
                request.PageSize,
                request.EmployeeId,
                request.PayrollGroupId,
                request.IncludeInactive),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(EmployeeSalaryPackageDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeSalaryPackageDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var package = await _sender.Send(new GetEmployeeSalaryPackageByIdQuery(id), cancellationToken);
        return Ok(package);
    }

    [HttpPost]
    [ProducesResponseType(typeof(EmployeeSalaryPackageDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeSalaryPackageDto>> Create(
        [FromBody] CreateEmployeeSalaryPackageRequest request,
        CancellationToken cancellationToken)
    {
        var package = await _sender.Send(
            new CreateEmployeeSalaryPackageCommand(
                request.EmployeeId,
                request.PayrollGroupId,
                request.EffectiveFrom,
                request.EffectiveTo,
                request.Components.Select(ToInput).ToArray(),
                request.Notes),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = package.Id }, package);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(EmployeeSalaryPackageDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeSalaryPackageDto>> Update(
        Guid id,
        [FromBody] UpdateEmployeeSalaryPackageRequest request,
        CancellationToken cancellationToken)
    {
        var package = await _sender.Send(
            new UpdateEmployeeSalaryPackageCommand(
                id,
                request.EmployeeId,
                request.PayrollGroupId,
                request.EffectiveFrom,
                request.EffectiveTo,
                request.IsActive,
                request.Components.Select(ToInput).ToArray(),
                request.Notes),
            cancellationToken);

        return Ok(package);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeactivateEmployeeSalaryPackageCommand(id), cancellationToken);
        return NoContent();
    }

    private static EmployeeSalaryPackageComponentInput ToInput(EmployeeSalaryPackageComponentRequest component)
    {
        return new EmployeeSalaryPackageComponentInput(component.SalaryComponentId, component.Amount);
    }
}
