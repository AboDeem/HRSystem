namespace SMIT.HR.API.Contracts.Leave.LeaveRequests;

public sealed record CreateLeaveRequestRequest(
    Guid EmployeeId,
    Guid LeaveTypeId,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal TotalDays,
    string? Notes);
