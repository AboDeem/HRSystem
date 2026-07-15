using SMIT.HR.Domain.Attendance.Enums;

namespace SMIT.HR.API.Contracts.Attendance.Records;

public sealed class CreateAttendanceRecordRequest
{
    public Guid EmployeeId { get; init; }

    public DateOnly WorkDate { get; init; }

    public TimeOnly? CheckInTime { get; init; }

    public TimeOnly? CheckOutTime { get; init; }

    public AttendanceSourceType SourceType { get; init; }

    public AttendanceRecordStatus Status { get; init; }

    public Guid? ShiftId { get; init; }

    public Guid? WorkScheduleId { get; init; }

    public string? SourceReference { get; init; }

    public int OvertimeMinutes { get; init; }

    public string? Notes { get; init; }
}
