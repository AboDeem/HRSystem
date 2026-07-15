using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Organization;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Application.Organization.Dtos;
using SMIT.HR.Application.Organization.JobTitles.Commands.CreateJobTitle;
using SMIT.HR.Application.Organization.JobTitles.Commands.DeactivateJobTitle;
using SMIT.HR.Application.Organization.JobTitles.Commands.UpdateJobTitle;
using SMIT.HR.Application.Organization.JobTitles.Queries.GetJobTitleById;
using SMIT.HR.Application.Organization.JobTitles.Queries.GetJobTitles;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/organization/job-titles")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class JobTitlesController : ControllerBase
{
    private readonly ISender _sender;

    public JobTitlesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<JobTitleDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<JobTitleDto>>> GetJobTitles(
        [FromQuery] GetOrganizationRecordsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetJobTitlesQuery(
                request.PageNumber,
                request.PageSize,
                request.Search,
                request.IncludeInactive),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(JobTitleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<JobTitleDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var jobTitle = await _sender.Send(new GetJobTitleByIdQuery(id), cancellationToken);
        return Ok(jobTitle);
    }

    [HttpPost]
    [ProducesResponseType(typeof(JobTitleDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<JobTitleDto>> Create(
        [FromBody] CreateJobTitleRequest request,
        CancellationToken cancellationToken)
    {
        var jobTitle = await _sender.Send(
            new CreateJobTitleCommand(
                request.Code,
                request.NameEnglish,
                request.NameArabic,
                request.Description),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = jobTitle.Id }, jobTitle);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(JobTitleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<JobTitleDto>> Update(
        Guid id,
        [FromBody] UpdateJobTitleRequest request,
        CancellationToken cancellationToken)
    {
        var jobTitle = await _sender.Send(
            new UpdateJobTitleCommand(
                id,
                request.Code,
                request.NameEnglish,
                request.NameArabic,
                request.Description,
                request.IsActive),
            cancellationToken);

        return Ok(jobTitle);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeactivateJobTitleCommand(id), cancellationToken);
        return NoContent();
    }
}
