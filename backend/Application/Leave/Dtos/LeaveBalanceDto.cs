namespace SMIT.HR.Application.Leave.Dtos;

public sealed record LeaveBalanceDto(
    Guid Id,
    Guid EmployeeId,
    Guid LeaveTypeId,
    int Year,
    decimal OpeningBalanceDays,
    decimal AccruedBalanceDays,
    decimal UsedBalanceDays,
    decimal AdjustmentBalanceDays,
    decimal AvailableBalanceDays,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
