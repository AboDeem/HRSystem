namespace SMIT.HR.API.Contracts.Payroll.EmployeeSalaryPackages;

public sealed class GetEmployeeSalaryPackagesRequest
{
    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 20;

    public Guid? EmployeeId { get; init; }

    public Guid? PayrollGroupId { get; init; }

    public bool IncludeInactive { get; init; }
}
