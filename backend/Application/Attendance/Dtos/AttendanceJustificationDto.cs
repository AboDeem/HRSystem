using SMIT.HR.Domain.Attendance.Enums;

namespace SMIT.HR.Application.Attendance.Dtos;

public sealed record AttendanceJustificationDto(
    Guid Id,
    Guid EmployeeId,
    Guid? AttendanceRecordId,
    DateOnly WorkDate,
    AttendanceJustificationType JustificationType,
    string Reason,
    string? Notes,
    AttendanceJustificationStatus Status,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
