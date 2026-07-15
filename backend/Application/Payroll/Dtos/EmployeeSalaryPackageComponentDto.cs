namespace SMIT.HR.Application.Payroll.Dtos;

public sealed record EmployeeSalaryPackageComponentDto(
    Guid Id,
    Guid SalaryComponentId,
    decimal Amount);
