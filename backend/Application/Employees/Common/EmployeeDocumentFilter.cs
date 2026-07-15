using SMIT.HR.Domain.Employees.Documents;

namespace SMIT.HR.Application.Employees.Common;

public sealed record EmployeeDocumentFilter(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null,
    string? Search = null,
    EmployeeDocumentType? DocumentType = null,
    DateOnly? ExpiringBefore = null,
    bool IncludeInactive = false);
