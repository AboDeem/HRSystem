using SMIT.HR.Domain.Employees.Documents;

namespace SMIT.HR.Application.Employees.Dtos;

public sealed record EmployeeDocumentDto(
    Guid Id,
    Guid EmployeeId,
    EmployeeDocumentType DocumentType,
    string ReferenceNumber,
    DateOnly? IssueDate,
    DateOnly? ExpiryDate,
    string? IssuingAuthority,
    string? Notes,
    string? FileName,
    string? FilePath,
    string? StorageReference,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
