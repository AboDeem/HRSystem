using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Employees.Dtos;
using SMIT.HR.Domain.Employees.Documents;

namespace SMIT.HR.Application.Employees.Common;

internal static class EmployeeDocumentMappings
{
    public static EmployeeDocumentDto ToDto(this EmployeeDocument document)
    {
        return new EmployeeDocumentDto(
            document.Id,
            document.EmployeeId,
            document.DocumentType,
            document.ReferenceNumber,
            document.IssueDate,
            document.ExpiryDate,
            document.IssuingAuthority,
            document.Notes,
            document.FileName,
            document.FilePath,
            document.StorageReference,
            document.IsActive,
            document.CreatedAtUtc,
            document.ModifiedAtUtc);
    }

    public static PagedResult<EmployeeDocumentDto> ToDtoResult(this PagedResult<EmployeeDocument> documents)
    {
        return new PagedResult<EmployeeDocumentDto>(
            documents.Items.Select(ToDto).ToArray(),
            documents.TotalCount,
            documents.PageNumber,
            documents.PageSize);
    }
}
