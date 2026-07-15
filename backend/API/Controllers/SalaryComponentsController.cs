using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Payroll.SalaryComponents;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Application.Payroll.SalaryComponents.Commands.CreateSalaryComponent;
using SMIT.HR.Application.Payroll.SalaryComponents.Commands.DeactivateSalaryComponent;
using SMIT.HR.Application.Payroll.SalaryComponents.Commands.UpdateSalaryComponent;
using SMIT.HR.Application.Payroll.SalaryComponents.Queries.GetSalaryComponentById;
using SMIT.HR.Application.Payroll.SalaryComponents.Queries.GetSalaryComponents;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/payroll/salary-components")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class SalaryComponentsController : ControllerBase
{
    private readonly ISender _sender;

    public SalaryComponentsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<SalaryComponentDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<SalaryComponentDto>>> GetComponents(
        [FromQuery] GetSalaryComponentsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetSalaryComponentsQuery(
                request.PageNumber,
                request.PageSize,
                request.Search,
                request.Type,
                request.Category,
                request.IncludeInactive),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(SalaryComponentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SalaryComponentDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var component = await _sender.Send(new GetSalaryComponentByIdQuery(id), cancellationToken);
        return Ok(component);
    }

    [HttpPost]
    [ProducesResponseType(typeof(SalaryComponentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SalaryComponentDto>> Create(
        [FromBody] CreateSalaryComponentRequest request,
        CancellationToken cancellationToken)
    {
        var component = await _sender.Send(
            new CreateSalaryComponentCommand(
                request.Code,
                request.NameEnglish,
                request.NameArabic,
                request.Type,
                request.Category,
                request.IsFixed,
                request.DefaultAmount,
                request.Description),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = component.Id }, component);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(SalaryComponentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SalaryComponentDto>> Update(
        Guid id,
        [FromBody] UpdateSalaryComponentRequest request,
        CancellationToken cancellationToken)
    {
        var component = await _sender.Send(
            new UpdateSalaryComponentCommand(
                id,
                request.Code,
                request.NameEnglish,
                request.NameArabic,
                request.Type,
                request.Category,
                request.IsFixed,
                request.DefaultAmount,
                request.Description,
                request.IsActive),
            cancellationToken);

        return Ok(component);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeactivateSalaryComponentCommand(id), cancellationToken);
        return NoContent();
    }
}
