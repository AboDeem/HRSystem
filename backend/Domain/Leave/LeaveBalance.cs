using SMIT.HR.Domain.Common;

namespace SMIT.HR.Domain.Leave;

public sealed class LeaveBalance : AuditableEntity
{
    private LeaveBalance()
    {
    }

    private LeaveBalance(
        Guid employeeId,
        Guid leaveTypeId,
        int year,
        decimal openingBalanceDays,
        decimal accruedBalanceDays,
        decimal usedBalanceDays,
        decimal adjustmentBalanceDays)
    {
        UpdateDetails(
            employeeId,
            leaveTypeId,
            year,
            openingBalanceDays,
            accruedBalanceDays,
            usedBalanceDays,
            adjustmentBalanceDays);
    }

    public Guid EmployeeId { get; private set; }
    public Guid LeaveTypeId { get; private set; }
    public int Year { get; private set; }
    public decimal OpeningBalanceDays { get; private set; }
    public decimal AccruedBalanceDays { get; private set; }
    public decimal UsedBalanceDays { get; private set; }
    public decimal AdjustmentBalanceDays { get; private set; }
    public decimal AvailableBalanceDays => OpeningBalanceDays + AccruedBalanceDays + AdjustmentBalanceDays - UsedBalanceDays;

    public static LeaveBalance Create(
        Guid employeeId,
        Guid leaveTypeId,
        int year,
        decimal openingBalanceDays,
        decimal accruedBalanceDays,
        decimal usedBalanceDays,
        decimal adjustmentBalanceDays)
    {
        return new LeaveBalance(
            employeeId,
            leaveTypeId,
            year,
            openingBalanceDays,
            accruedBalanceDays,
            usedBalanceDays,
            adjustmentBalanceDays);
    }

    public void UpdateDetails(
        Guid employeeId,
        Guid leaveTypeId,
        int year,
        decimal openingBalanceDays,
        decimal accruedBalanceDays,
        decimal usedBalanceDays,
        decimal adjustmentBalanceDays)
    {
        ValidateId(employeeId, nameof(employeeId));
        ValidateId(leaveTypeId, nameof(leaveTypeId));
        if (year is < 2000 or > 2100)
        {
            throw new ArgumentException("Leave balance year is outside the supported range.", nameof(year));
        }

        ValidateNonNegative(openingBalanceDays, nameof(openingBalanceDays));
        ValidateNonNegative(accruedBalanceDays, nameof(accruedBalanceDays));
        ValidateNonNegative(usedBalanceDays, nameof(usedBalanceDays));

        EmployeeId = employeeId;
        LeaveTypeId = leaveTypeId;
        Year = year;
        OpeningBalanceDays = openingBalanceDays;
        AccruedBalanceDays = accruedBalanceDays;
        UsedBalanceDays = usedBalanceDays;
        AdjustmentBalanceDays = adjustmentBalanceDays;
    }

    private static void ValidateId(Guid id, string parameterName)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Identifier is required.", parameterName);
        }
    }

    private static void ValidateNonNegative(decimal value, string parameterName)
    {
        if (value < 0)
        {
            throw new ArgumentException("Balance values cannot be negative.", parameterName);
        }
    }
}
