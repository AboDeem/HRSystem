using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.Common;

public sealed record PayrollGroupFilter(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    bool IncludeInactive = false);

public sealed record SalaryComponentFilter(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    SalaryComponentType? Type = null,
    SalaryComponentCategory? Category = null,
    bool IncludeInactive = false);

public sealed record EmployeeSalaryPackageFilter(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null,
    Guid? PayrollGroupId = null,
    bool IncludeInactive = false);
