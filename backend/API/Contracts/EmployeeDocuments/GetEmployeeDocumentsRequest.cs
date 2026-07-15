using SMIT.HR.Domain.Employees.Documents;

namespace SMIT.HR.API.Contracts.EmployeeDocuments;

public sealed class GetEmployeeDocumentsRequest
{
    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 20;

    public string? Search { get; init; }

    public EmployeeDocumentType? DocumentType { get; init; }

    public DateOnly? ExpiringBefore { get; init; }

    public bool IncludeInactive { get; init; }
}
