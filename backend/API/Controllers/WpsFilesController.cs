using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Payroll.Wps;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Application.Payroll.Wps.Commands.GenerateWpsFile;
using SMIT.HR.Application.Payroll.Wps.Commands.MarkWpsFileDownloaded;
using SMIT.HR.Application.Payroll.Wps.Queries.GetWpsFileById;
using SMIT.HR.Application.Payroll.Wps.Queries.GetWpsFileLines;
using SMIT.HR.Application.Payroll.Wps.Queries.GetWpsFiles;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/payroll/wps-files")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class WpsFilesController : ControllerBase
{
    private readonly ISender _sender;

    public WpsFilesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<WpsFileDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<WpsFileDto>>> GetWpsFiles(
        [FromQuery] GetWpsFilesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetWpsFilesQuery(
                request.PageNumber,
                request.PageSize,
                request.PayrollRunId,
                request.Status,
                request.IncludeInactive),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(WpsFileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WpsFileDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var wpsFile = await _sender.Send(new GetWpsFileByIdQuery(id), cancellationToken);
        return Ok(wpsFile);
    }

    [HttpGet("{id:guid}/lines")]
    [ProducesResponseType(typeof(PagedResult<WpsFileLineDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResult<WpsFileLineDto>>> GetLines(
        Guid id,
        [FromQuery] GetWpsFileLinesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetWpsFileLinesQuery(id, request.PageNumber, request.PageSize, request.EmployeeId),
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("from-payroll-run/{payrollRunId:guid}")]
    [ProducesResponseType(typeof(WpsFileGenerationResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<WpsFileGenerationResultDto>> GenerateFromPayrollRun(
        Guid payrollRunId,
        [FromBody] GenerateWpsFileRequest? request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GenerateWpsFileCommand(payrollRunId, GetCurrentUserId(), request?.Notes),
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{id:guid}/mark-downloaded")]
    [ProducesResponseType(typeof(WpsFileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<WpsFileDto>> MarkDownloaded(Guid id, CancellationToken cancellationToken)
    {
        var wpsFile = await _sender.Send(new MarkWpsFileDownloadedCommand(id), cancellationToken);
        return Ok(wpsFile);
    }

    private Guid? GetCurrentUserId()
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(userIdValue, out var userId) ? userId : null;
    }
}
