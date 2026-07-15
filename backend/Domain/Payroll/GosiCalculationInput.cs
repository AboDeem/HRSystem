namespace SMIT.HR.Domain.Payroll;

public sealed record GosiCalculationInput(
    decimal BasicSalary,
    decimal HousingAllowance,
    decimal OtherAllowances,
    bool IsSaudiNational,
    bool IsGosiEligible);
