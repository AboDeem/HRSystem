using SMIT.HR.Domain.Common;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Domain.Payroll.PayrollRuns;

public sealed class PayrollPeriod : AuditableEntity
{
    private PayrollPeriod()
    {
    }

    private PayrollPeriod(string code, string name, DateOnly startDate, DateOnly endDate)
    {
        ValidateDateRange(startDate, endDate);

        Code = NormalizeCode(code);
        Name = NormalizeDisplayValue(name);
        StartDate = startDate;
        EndDate = endDate;
        Status = PayrollPeriodStatus.Open;
        IsActive = true;
    }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public DateOnly StartDate { get; private set; }

    public DateOnly EndDate { get; private set; }

    public PayrollPeriodStatus Status { get; private set; }

    public bool IsActive { get; private set; }

    public static PayrollPeriod Create(string code, string name, DateOnly startDate, DateOnly endDate)
    {
        return new PayrollPeriod(code, name, startDate, endDate);
    }

    public void Lock()
    {
        if (Status == PayrollPeriodStatus.Closed)
        {
            throw new InvalidOperationException("Closed payroll periods cannot be locked.");
        }

        Status = PayrollPeriodStatus.Locked;
    }

    public void Close()
    {
        Status = PayrollPeriodStatus.Closed;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    private static void ValidateDateRange(DateOnly startDate, DateOnly endDate)
    {
        if (endDate < startDate)
        {
            throw new ArgumentException("Payroll period end date cannot be earlier than start date.", nameof(endDate));
        }
    }

    private static string NormalizeCode(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Code is required.", nameof(value));
        }

        return value.Trim().ToUpperInvariant();
    }

    private static string NormalizeDisplayValue(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Name is required.", nameof(value));
        }

        return value.Trim();
    }
}
