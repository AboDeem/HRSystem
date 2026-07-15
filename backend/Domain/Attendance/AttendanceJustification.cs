using SMIT.HR.Domain.Attendance.Enums;
using SMIT.HR.Domain.Common;

namespace SMIT.HR.Domain.Attendance;

public sealed class AttendanceJustification : AuditableEntity
{
    private AttendanceJustification()
    {
    }

    private AttendanceJustification(
        Guid employeeId,
        Guid? attendanceRecordId,
        DateOnly workDate,
        AttendanceJustificationType justificationType,
        string reason,
        string? notes)
    {
        ValidateEmployeeId(employeeId);
        ValidateOptionalId(attendanceRecordId, nameof(attendanceRecordId));

        EmployeeId = employeeId;
        AttendanceRecordId = attendanceRecordId;
        WorkDate = workDate;
        JustificationType = justificationType;
        Reason = NormalizeDisplayValue(reason);
        Notes = NormalizeOptionalDisplayValue(notes);
        Status = AttendanceJustificationStatus.Draft;
    }

    public Guid EmployeeId { get; private set; }

    public Guid? AttendanceRecordId { get; private set; }

    public DateOnly WorkDate { get; private set; }

    public AttendanceJustificationType JustificationType { get; private set; }

    public string Reason { get; private set; } = string.Empty;

    public string? Notes { get; private set; }

    public AttendanceJustificationStatus Status { get; private set; }

    public static AttendanceJustification Create(
        Guid employeeId,
        Guid? attendanceRecordId,
        DateOnly workDate,
        AttendanceJustificationType justificationType,
        string reason,
        string? notes)
    {
        return new AttendanceJustification(
            employeeId,
            attendanceRecordId,
            workDate,
            justificationType,
            reason,
            notes);
    }

    private static void ValidateEmployeeId(Guid employeeId)
    {
        if (employeeId == Guid.Empty)
        {
            throw new ArgumentException("Employee id is required.", nameof(employeeId));
        }
    }

    private static void ValidateOptionalId(Guid? id, string parameterName)
    {
        if (id.HasValue && id.Value == Guid.Empty)
        {
            throw new ArgumentException("Identifier cannot be empty.", parameterName);
        }
    }

    private static string NormalizeDisplayValue(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", nameof(value));
        }

        return value.Trim();
    }

    private static string? NormalizeOptionalDisplayValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
