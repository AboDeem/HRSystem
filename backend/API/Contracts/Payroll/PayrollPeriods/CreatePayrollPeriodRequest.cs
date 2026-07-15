namespace SMIT.HR.API.Contracts.Payroll.PayrollPeriods;

public sealed class CreatePayrollPeriodRequest
{
    public string Code { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public DateOnly StartDate { get; init; }

    public DateOnly EndDate { get; init; }
}
