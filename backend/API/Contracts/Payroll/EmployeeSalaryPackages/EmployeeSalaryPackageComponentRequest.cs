namespace SMIT.HR.API.Contracts.Payroll.EmployeeSalaryPackages;

public sealed class EmployeeSalaryPackageComponentRequest
{
    public Guid SalaryComponentId { get; init; }

    public decimal Amount { get; init; }
}
