namespace SMIT.HR.API.Contracts.Payroll.PayrollRuns;

public sealed class CreatePayrollRunRequest
{
    public Guid PayrollPeriodId { get; init; }

    public Guid? PayrollGroupId { get; init; }

    public string? Notes { get; init; }
}
