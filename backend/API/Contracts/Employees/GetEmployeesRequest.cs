using SMIT.HR.Domain.Employees.Enums;

namespace SMIT.HR.API.Contracts.Employees;

public sealed class GetEmployeesRequest
{
    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 20;

    public string? Search { get; init; }

    public string? DepartmentCode { get; init; }

    public EmploymentStatus? Status { get; init; }
}
