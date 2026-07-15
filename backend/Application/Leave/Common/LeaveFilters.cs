using SMIT.HR.Domain.Leave.Enums;

namespace SMIT.HR.Application.Leave.Common;

public sealed record LeaveTypeFilter(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    LeaveCategory? Category = null,
    bool IncludeInactive = false);

public sealed record LeaveBalanceFilter(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null,
    Guid? LeaveTypeId = null,
    int? Year = null);

public sealed record LeaveRequestFilter(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null,
    Guid? LeaveTypeId = null,
    LeaveRequestStatus? Status = null);

public sealed record HolidayFilter(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    int? Year = null,
    bool IncludeInactive = false);
