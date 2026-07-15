using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.EmployeeDocuments;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Application.Employees.Documents.Commands.CreateEmployeeDocument;
using SMIT.HR.Application.Employees.Documents.Commands.DeactivateEmployeeDocument;
using SMIT.HR.Application.Employees.Documents.Commands.UpdateEmployeeDocument;
using SMIT.HR.Application.Employees.Documents.Queries.GetEmployeeDocumentById;
using SMIT.HR.Application.Employees.Documents.Queries.GetEmployeeDocuments;
using SMIT.HR.Application.Employees.Dtos;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/employees/{employeeId:guid}/documents")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
public sealed class EmployeeDocumentsController : ControllerBase
{
    private readonly ISender _sender;

    public EmployeeDocumentsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<EmployeeDocumentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResult<EmployeeDocumentDto>>> GetDocuments(
        Guid employeeId,
        [FromQuery] GetEmployeeDocumentsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetEmployeeDocumentsQuery(
                employeeId,
                request.PageNumber,
                request.PageSize,
                request.Search,
                request.DocumentType,
                request.ExpiringBefore,
                request.IncludeInactive),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{documentId:guid}")]
    [ProducesResponseType(typeof(EmployeeDocumentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeDocumentDto>> GetById(
        Guid employeeId,
        Guid documentId,
        CancellationToken cancellationToken)
    {
        var document = await _sender.Send(
            new GetEmployeeDocumentByIdQuery(employeeId, documentId),
            cancellationToken);

        return Ok(document);
    }

    [HttpPost]
    [ProducesResponseType(typeof(EmployeeDocumentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeDocumentDto>> Create(
        Guid employeeId,
        [FromBody] CreateEmployeeDocumentRequest request,
        CancellationToken cancellationToken)
    {
        var document = await _sender.Send(
            new CreateEmployeeDocumentCommand(
                employeeId,
                request.DocumentType,
                request.ReferenceNumber,
                request.IssueDate,
                request.ExpiryDate,
                request.IssuingAuthority,
                request.Notes,
                request.FileName,
                request.FilePath,
                request.StorageReference),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { employeeId, documentId = document.Id }, document);
    }

    [HttpPut("{documentId:guid}")]
    [ProducesResponseType(typeof(EmployeeDocumentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeDocumentDto>> Update(
        Guid employeeId,
        Guid documentId,
        [FromBody] UpdateEmployeeDocumentRequest request,
        CancellationToken cancellationToken)
    {
        var document = await _sender.Send(
            new UpdateEmployeeDocumentCommand(
                employeeId,
                documentId,
                request.DocumentType,
                request.ReferenceNumber,
                request.IssueDate,
                request.ExpiryDate,
                request.IssuingAuthority,
                request.Notes,
                request.FileName,
                request.FilePath,
                request.StorageReference,
                request.IsActive),
            cancellationToken);

        return Ok(document);
    }

    [HttpDelete("{documentId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(
        Guid employeeId,
        Guid documentId,
        CancellationToken cancellationToken)
    {
        await _sender.Send(new DeactivateEmployeeDocumentCommand(employeeId, documentId), cancellationToken);
        return NoContent();
    }
}
