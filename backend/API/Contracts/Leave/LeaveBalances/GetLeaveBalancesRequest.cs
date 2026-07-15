namespace SMIT.HR.API.Contracts.Leave.LeaveBalances;

public sealed record GetLeaveBalancesRequest(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null,
    Guid? LeaveTypeId = null,
    int? Year = null);
