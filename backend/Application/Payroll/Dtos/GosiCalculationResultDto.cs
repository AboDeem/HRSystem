namespace SMIT.HR.Application.Payroll.Dtos;

public sealed record GosiCalculationResultDto(
    decimal BasicSalary,
    decimal HousingAllowance,
    decimal OtherAllowances,
    decimal GrossSalary,
    decimal GosiWage,
    decimal EmployeeAnnuitiesContribution,
    decimal EmployeeSanedContribution,
    decimal TotalEmployeeDeduction,
    decimal EmployerAnnuitiesContribution,
    decimal EmployerSanedContribution,
    decimal OccupationalHazardContribution,
    decimal TotalEmployerContribution,
    decimal NetSalaryBeforeOtherDeductions,
    bool IsSaudiNational,
    bool IsGosiEligible);
