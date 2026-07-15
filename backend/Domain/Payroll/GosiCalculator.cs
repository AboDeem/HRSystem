namespace SMIT.HR.Domain.Payroll;

public static class GosiCalculator
{
    // Contribution rates and wage limits are kept together for payroll review.
    // معدلات الاشتراك وحدود الأجر مجمعة لتسهيل مراجعة الرواتب.
    private const decimal SaudiEmployeeAnnuitiesRate = 0.09m;
    private const decimal SaudiEmployerAnnuitiesRate = 0.09m;
    private const decimal SanedEmployeeRate = 0.0075m;
    private const decimal SanedEmployerRate = 0.0075m;
    private const decimal OccupationalHazardRate = 0.02m;
    private const decimal SaudiGosiWageFloor = 1500m;
    private const decimal GosiWageCeiling = 45000m;

    // Calculates employee deductions and employer contributions for GOSI.
    // يحسب استقطاعات الموظف ومساهمات صاحب العمل في GOSI.
    public static GosiCalculationResult Calculate(GosiCalculationInput input)
    {
        var basicSalary = RoundCurrency(input.BasicSalary);
        var housingAllowance = RoundCurrency(input.HousingAllowance);
        var otherAllowances = RoundCurrency(input.OtherAllowances);
        var grossSalary = RoundCurrency(basicSalary + housingAllowance + otherAllowances);

        // Ineligible employees keep gross salary without GOSI deductions.
        // الموظفون غير المؤهلين يحتفظون بالراتب الإجمالي بدون استقطاعات GOSI.
        if (!input.IsGosiEligible)
        {
            return new GosiCalculationResult(
                basicSalary,
                housingAllowance,
                otherAllowances,
                grossSalary,
                0m,
                0m,
                0m,
                0m,
                0m,
                0m,
                0m,
                0m,
                grossSalary,
                input.IsSaudiNational,
                input.IsGosiEligible);
        }

        var contributableWage = RoundCurrency(basicSalary + housingAllowance);
        // Saudi employees use floor and ceiling, while non-Saudis use the ceiling only.
        // السعوديون يخضعون للحد الأدنى والأعلى، وغير السعوديين للحد الأعلى فقط.
        var gosiWage = input.IsSaudiNational
            ? Math.Clamp(contributableWage, SaudiGosiWageFloor, GosiWageCeiling)
            : Math.Min(contributableWage, GosiWageCeiling);

        var employeeAnnuities = input.IsSaudiNational
            ? RoundCurrency(gosiWage * SaudiEmployeeAnnuitiesRate)
            : 0m;

        var employeeSaned = input.IsSaudiNational
            ? RoundCurrency(gosiWage * SanedEmployeeRate)
            : 0m;

        var employerAnnuities = input.IsSaudiNational
            ? RoundCurrency(gosiWage * SaudiEmployerAnnuitiesRate)
            : 0m;

        var employerSaned = input.IsSaudiNational
            ? RoundCurrency(gosiWage * SanedEmployerRate)
            : 0m;

        var occupationalHazard = RoundCurrency(gosiWage * OccupationalHazardRate);
        var totalEmployeeDeduction = RoundCurrency(employeeAnnuities + employeeSaned);
        var totalEmployerContribution = RoundCurrency(employerAnnuities + employerSaned + occupationalHazard);
        var netSalaryBeforeOtherDeductions = RoundCurrency(grossSalary - totalEmployeeDeduction);

        return new GosiCalculationResult(
            basicSalary,
            housingAllowance,
            otherAllowances,
            grossSalary,
            gosiWage,
            employeeAnnuities,
            employeeSaned,
            totalEmployeeDeduction,
            employerAnnuities,
            employerSaned,
            occupationalHazard,
            totalEmployerContribution,
            netSalaryBeforeOtherDeductions,
            input.IsSaudiNational,
            input.IsGosiEligible);
    }

    // Payroll amounts are rounded consistently to two decimal places.
    // مبالغ الرواتب تقرب بثبات إلى منزلتين عشريتين.
    private static decimal RoundCurrency(decimal value)
    {
        return decimal.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}
