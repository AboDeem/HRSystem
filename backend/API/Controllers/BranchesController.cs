using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Organization;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Application.Organization.Branches.Commands.CreateBranch;
using SMIT.HR.Application.Organization.Branches.Commands.DeactivateBranch;
using SMIT.HR.Application.Organization.Branches.Commands.UpdateBranch;
using SMIT.HR.Application.Organization.Branches.Queries.GetBranchById;
using SMIT.HR.Application.Organization.Branches.Queries.GetBranches;
using SMIT.HR.Application.Organization.Dtos;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/organization/branches")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class BranchesController : ControllerBase
{
    private readonly ISender _sender;

    public BranchesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<BranchDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<BranchDto>>> GetBranches(
        [FromQuery] GetOrganizationRecordsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetBranchesQuery(
                request.PageNumber,
                request.PageSize,
                request.Search,
                request.IncludeInactive),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BranchDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BranchDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var branch = await _sender.Send(new GetBranchByIdQuery(id), cancellationToken);
        return Ok(branch);
    }

    [HttpPost]
    [ProducesResponseType(typeof(BranchDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BranchDto>> Create(
        [FromBody] CreateBranchRequest request,
        CancellationToken cancellationToken)
    {
        var branch = await _sender.Send(
            new CreateBranchCommand(
                request.Code,
                request.NameEnglish,
                request.NameArabic,
                request.City,
                request.Address),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = branch.Id }, branch);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(BranchDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BranchDto>> Update(
        Guid id,
        [FromBody] UpdateBranchRequest request,
        CancellationToken cancellationToken)
    {
        var branch = await _sender.Send(
            new UpdateBranchCommand(
                id,
                request.Code,
                request.NameEnglish,
                request.NameArabic,
                request.City,
                request.Address,
                request.IsActive),
            cancellationToken);

        return Ok(branch);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeactivateBranchCommand(id), cancellationToken);
        return NoContent();
    }
}
