using SMIT.HR.Domain.Attendance.Enums;

namespace SMIT.HR.API.Contracts.Attendance.Justifications;

public sealed class CreateAttendanceJustificationRequest
{
    public Guid EmployeeId { get; init; }

    public Guid? AttendanceRecordId { get; init; }

    public DateOnly WorkDate { get; init; }

    public AttendanceJustificationType JustificationType { get; init; }

    public string Reason { get; init; } = string.Empty;

    public string? Notes { get; init; }
}
