using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll;

namespace SMIT.HR.Application.Payroll.Common;

internal static class PayrollMappings
{
    public static GosiCalculationResultDto ToDto(this GosiCalculationResult result)
    {
        return new GosiCalculationResultDto(
            result.BasicSalary,
            result.HousingAllowance,
            result.OtherAllowances,
            result.GrossSalary,
            result.GosiWage,
            result.EmployeeAnnuitiesContribution,
            result.EmployeeSanedContribution,
            result.TotalEmployeeDeduction,
            result.EmployerAnnuitiesContribution,
            result.EmployerSanedContribution,
            result.OccupationalHazardContribution,
            result.TotalEmployerContribution,
            result.NetSalaryBeforeOtherDeductions,
            result.IsSaudiNational,
            result.IsGosiEligible);
    }
}
