namespace SMIT.HR.API.Contracts.Leave.LeaveBalances;

public sealed record CreateLeaveBalanceRequest(
    Guid EmployeeId,
    Guid LeaveTypeId,
    int Year,
    decimal OpeningBalanceDays,
    decimal AccruedBalanceDays,
    decimal UsedBalanceDays,
    decimal AdjustmentBalanceDays);
