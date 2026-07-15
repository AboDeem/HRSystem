namespace SMIT.HR.API.Contracts.Payroll;

public sealed class CalculateGosiRequest
{
    public decimal BasicSalary { get; init; }

    public decimal HousingAllowance { get; init; }

    public decimal OtherAllowances { get; init; }

    public bool IsSaudiNational { get; init; }

    public bool IsGosiEligible { get; init; }
}
