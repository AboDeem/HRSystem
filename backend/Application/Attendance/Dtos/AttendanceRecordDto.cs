using SMIT.HR.Domain.Attendance.Enums;

namespace SMIT.HR.Application.Attendance.Dtos;

public sealed record AttendanceRecordDto(
    Guid Id,
    Guid EmployeeId,
    DateOnly WorkDate,
    TimeOnly? CheckInTime,
    TimeOnly? CheckOutTime,
    AttendanceSourceType SourceType,
    AttendanceRecordStatus Status,
    Guid? ShiftId,
    Guid? WorkScheduleId,
    string? SourceReference,
    int OvertimeMinutes,
    string? Notes,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
