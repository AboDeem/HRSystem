using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Payroll.BankExports;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Application.Payroll.BankExports.Commands.GenerateBankExportBatch;
using SMIT.HR.Application.Payroll.BankExports.Commands.MarkBankExportBatchDownloaded;
using SMIT.HR.Application.Payroll.BankExports.Queries.GetBankExportBatchById;
using SMIT.HR.Application.Payroll.BankExports.Queries.GetBankExportBatches;
using SMIT.HR.Application.Payroll.BankExports.Queries.GetBankExportLines;
using SMIT.HR.Application.Payroll.Dtos;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/payroll/bank-export-batches")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class BankExportBatchesController : ControllerBase
{
    private readonly ISender _sender;

    public BankExportBatchesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<BankExportBatchDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<BankExportBatchDto>>> GetBatches(
        [FromQuery] GetBankExportBatchesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetBankExportBatchesQuery(
                request.PageNumber,
                request.PageSize,
                request.PayrollRunId,
                request.WpsFileId,
                request.Status,
                request.IncludeInactive),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BankExportBatchDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BankExportBatchDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var batch = await _sender.Send(new GetBankExportBatchByIdQuery(id), cancellationToken);
        return Ok(batch);
    }

    [HttpGet("{id:guid}/lines")]
    [ProducesResponseType(typeof(PagedResult<BankExportLineDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResult<BankExportLineDto>>> GetLines(
        Guid id,
        [FromQuery] GetBankExportLinesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetBankExportLinesQuery(id, request.PageNumber, request.PageSize, request.EmployeeId),
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("from-payroll-run/{payrollRunId:guid}")]
    [ProducesResponseType(typeof(BankExportGenerationResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BankExportGenerationResultDto>> GenerateFromPayrollRun(
        Guid payrollRunId,
        [FromBody] GenerateBankExportBatchRequest? request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GenerateBankExportBatchCommand(
                payrollRunId,
                request?.WpsFileId,
                GetCurrentUserId(),
                request?.BankName,
                request?.BankCode,
                request?.Notes),
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{id:guid}/mark-downloaded")]
    [ProducesResponseType(typeof(BankExportBatchDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BankExportBatchDto>> MarkDownloaded(
        Guid id,
        CancellationToken cancellationToken)
    {
        var batch = await _sender.Send(new MarkBankExportBatchDownloadedCommand(id), cancellationToken);
        return Ok(batch);
    }

    private Guid? GetCurrentUserId()
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(userIdValue, out var userId) ? userId : null;
    }
}
