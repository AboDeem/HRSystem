namespace SMIT.HR.Application.Payroll.Common;

public sealed record EmployeeSalaryPackageComponentInput(
    Guid SalaryComponentId,
    decimal Amount);
