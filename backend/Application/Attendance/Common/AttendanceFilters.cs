namespace SMIT.HR.Application.Attendance.Common;

public sealed record ShiftFilter(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    bool IncludeInactive = false);

public sealed record WorkScheduleFilter(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    bool IncludeInactive = false);

public sealed record AttendanceRecordFilter(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null,
    DateOnly? WorkDateFrom = null,
    DateOnly? WorkDateTo = null);

public sealed record AttendanceJustificationFilter(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null,
    DateOnly? WorkDateFrom = null,
    DateOnly? WorkDateTo = null);
