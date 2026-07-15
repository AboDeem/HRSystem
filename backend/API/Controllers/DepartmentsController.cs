using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Organization;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Application.Organization.Departments.Commands.CreateDepartment;
using SMIT.HR.Application.Organization.Departments.Commands.DeactivateDepartment;
using SMIT.HR.Application.Organization.Departments.Commands.UpdateDepartment;
using SMIT.HR.Application.Organization.Departments.Queries.GetDepartmentById;
using SMIT.HR.Application.Organization.Departments.Queries.GetDepartments;
using SMIT.HR.Application.Organization.Dtos;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/organization/departments")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class DepartmentsController : ControllerBase
{
    private readonly ISender _sender;

    public DepartmentsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<DepartmentDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<DepartmentDto>>> GetDepartments(
        [FromQuery] GetOrganizationRecordsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetDepartmentsQuery(
                request.PageNumber,
                request.PageSize,
                request.Search,
                request.IncludeInactive),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(DepartmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DepartmentDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var department = await _sender.Send(new GetDepartmentByIdQuery(id), cancellationToken);
        return Ok(department);
    }

    [HttpPost]
    [ProducesResponseType(typeof(DepartmentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DepartmentDto>> Create(
        [FromBody] CreateDepartmentRequest request,
        CancellationToken cancellationToken)
    {
        var department = await _sender.Send(
            new CreateDepartmentCommand(
                request.Code,
                request.NameEnglish,
                request.NameArabic,
                request.Description),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = department.Id }, department);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(DepartmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DepartmentDto>> Update(
        Guid id,
        [FromBody] UpdateDepartmentRequest request,
        CancellationToken cancellationToken)
    {
        var department = await _sender.Send(
            new UpdateDepartmentCommand(
                id,
                request.Code,
                request.NameEnglish,
                request.NameArabic,
                request.Description,
                request.IsActive),
            cancellationToken);

        return Ok(department);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeactivateDepartmentCommand(id), cancellationToken);
        return NoContent();
    }
}
