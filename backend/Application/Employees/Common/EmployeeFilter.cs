using SMIT.HR.Domain.Employees.Enums;

namespace SMIT.HR.Application.Employees.Common;

public sealed record EmployeeFilter(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    string? DepartmentCode = null,
    EmploymentStatus? Status = null);
