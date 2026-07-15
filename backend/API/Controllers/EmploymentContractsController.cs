using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.EmploymentContracts;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Application.EmploymentContracts.Commands.CreateEmploymentContract;
using SMIT.HR.Application.EmploymentContracts.Commands.DeactivateEmploymentContract;
using SMIT.HR.Application.EmploymentContracts.Commands.UpdateEmploymentContract;
using SMIT.HR.Application.EmploymentContracts.Dtos;
using SMIT.HR.Application.EmploymentContracts.Queries.GetEmploymentContractById;
using SMIT.HR.Application.EmploymentContracts.Queries.GetEmploymentContracts;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/employment-contracts")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class EmploymentContractsController : ControllerBase
{
    private readonly ISender _sender;

    public EmploymentContractsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<EmploymentContractDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<EmploymentContractDto>>> GetContracts(
        [FromQuery] GetEmploymentContractsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetEmploymentContractsQuery(
                request.PageNumber,
                request.PageSize,
                request.Search,
                request.EmployeeId,
                request.IncludeInactive),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(EmploymentContractDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmploymentContractDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var contract = await _sender.Send(new GetEmploymentContractByIdQuery(id), cancellationToken);
        return Ok(contract);
    }

    [HttpPost]
    [ProducesResponseType(typeof(EmploymentContractDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EmploymentContractDto>> Create(
        [FromBody] CreateEmploymentContractRequest request,
        CancellationToken cancellationToken)
    {
        var contract = await _sender.Send(
            new CreateEmploymentContractCommand(
                request.EmployeeId,
                request.ContractNumber,
                request.ContractType,
                request.StartDate,
                request.EndDate,
                request.BasicSalary,
                request.HousingAllowance,
                request.TransportationAllowance,
                request.JobTitleId,
                request.DepartmentId,
                request.BranchId,
                request.Notes),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = contract.Id }, contract);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(EmploymentContractDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EmploymentContractDto>> Update(
        Guid id,
        [FromBody] UpdateEmploymentContractRequest request,
        CancellationToken cancellationToken)
    {
        var contract = await _sender.Send(
            new UpdateEmploymentContractCommand(
                id,
                request.EmployeeId,
                request.ContractNumber,
                request.ContractType,
                request.StartDate,
                request.EndDate,
                request.BasicSalary,
                request.HousingAllowance,
                request.TransportationAllowance,
                request.JobTitleId,
                request.DepartmentId,
                request.BranchId,
                request.Notes),
            cancellationToken);

        return Ok(contract);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeactivateEmploymentContractCommand(id), cancellationToken);
        return NoContent();
    }
}
