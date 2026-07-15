using SMIT.HR.Domain.Employees.Documents;

namespace SMIT.HR.API.Contracts.EmployeeDocuments;

public sealed class UpdateEmployeeDocumentRequest
{
    public EmployeeDocumentType DocumentType { get; init; }

    public string ReferenceNumber { get; init; } = string.Empty;

    public DateOnly? IssueDate { get; init; }

    public DateOnly? ExpiryDate { get; init; }

    public string? IssuingAuthority { get; init; }

    public string? Notes { get; init; }

    public string? FileName { get; init; }

    public string? FilePath { get; init; }

    public string? StorageReference { get; init; }

    public bool IsActive { get; init; } = true;
}
