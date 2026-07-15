using SMIT.HR.Domain.Common;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Domain.Payroll.PayrollRuns;

public sealed class PayrollRun : AuditableEntity
{
    private readonly List<PayrollRunEmployee> _employees = new();

    private PayrollRun()
    {
    }

    private PayrollRun(Guid payrollPeriodId, Guid? payrollGroupId, string? notes)
    {
        ValidateRequiredId(payrollPeriodId, nameof(payrollPeriodId));

        PayrollPeriodId = payrollPeriodId;
        PayrollGroupId = payrollGroupId;
        Notes = NormalizeOptionalDisplayValue(notes);
        Status = PayrollRunStatus.Draft;
    }

    public Guid PayrollPeriodId { get; private set; }

    public Guid? PayrollGroupId { get; private set; }

    public PayrollRunStatus Status { get; private set; }

    public DateTime? CalculatedAtUtc { get; private set; }

    public DateTime? FinalizedAtUtc { get; private set; }

    public string? Notes { get; private set; }

    public IReadOnlyCollection<PayrollRunEmployee> Employees => _employees;

    public static PayrollRun Create(Guid payrollPeriodId, Guid? payrollGroupId, string? notes)
    {
        return new PayrollRun(payrollPeriodId, payrollGroupId, notes);
    }

    public void Calculate(IEnumerable<PayrollRunEmployee> employeeResults, DateTime utcNow)
    {
        if (Status == PayrollRunStatus.Finalized)
        {
            throw new InvalidOperationException("Finalized payroll runs cannot be recalculated.");
        }

        if (Status != PayrollRunStatus.Draft)
        {
            throw new InvalidOperationException("Only draft payroll runs can be calculated in this minimal phase.");
        }

        var results = employeeResults.ToList();
        if (results.Count == 0)
        {
            throw new ArgumentException("Payroll run calculation requires at least one employee result.", nameof(employeeResults));
        }

        _employees.Clear();
        _employees.AddRange(results);
        Status = PayrollRunStatus.Calculated;
        CalculatedAtUtc = utcNow;
    }

    public void FinalizeRun(DateTime utcNow)
    {
        if (Status != PayrollRunStatus.Calculated)
        {
            throw new InvalidOperationException("Only calculated payroll runs can be finalized.");
        }

        Status = PayrollRunStatus.Finalized;
        FinalizedAtUtc = utcNow;
    }

    public void Cancel()
    {
        if (Status == PayrollRunStatus.Finalized)
        {
            throw new InvalidOperationException("Finalized payroll runs cannot be cancelled.");
        }

        Status = PayrollRunStatus.Cancelled;
    }

    private static void ValidateRequiredId(Guid value, string parameterName)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("Identifier is required.", parameterName);
        }
    }

    private static string? NormalizeOptionalDisplayValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
