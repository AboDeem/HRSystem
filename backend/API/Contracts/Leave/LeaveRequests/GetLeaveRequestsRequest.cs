using SMIT.HR.Domain.Leave.Enums;

namespace SMIT.HR.API.Contracts.Leave.LeaveRequests;

public sealed record GetLeaveRequestsRequest(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null,
    Guid? LeaveTypeId = null,
    LeaveRequestStatus? Status = null);
