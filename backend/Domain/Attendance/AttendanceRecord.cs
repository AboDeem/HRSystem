using SMIT.HR.Domain.Attendance.Enums;
using SMIT.HR.Domain.Common;

namespace SMIT.HR.Domain.Attendance;

public sealed class AttendanceRecord : AuditableEntity
{
    private AttendanceRecord()
    {
    }

    private AttendanceRecord(
        Guid employeeId,
        DateOnly workDate,
        TimeOnly? checkInTime,
        TimeOnly? checkOutTime,
        AttendanceSourceType sourceType,
        AttendanceRecordStatus status,
        Guid? shiftId,
        Guid? workScheduleId,
        string? sourceReference,
        int overtimeMinutes,
        string? notes)
    {
        UpdateDetails(
            employeeId,
            workDate,
            checkInTime,
            checkOutTime,
            sourceType,
            status,
            shiftId,
            workScheduleId,
            sourceReference,
            overtimeMinutes,
            notes);
    }

    public Guid EmployeeId { get; private set; }

    public DateOnly WorkDate { get; private set; }

    public TimeOnly? CheckInTime { get; private set; }

    public TimeOnly? CheckOutTime { get; private set; }

    public AttendanceSourceType SourceType { get; private set; }

    public AttendanceRecordStatus Status { get; private set; }

    public Guid? ShiftId { get; private set; }

    public Guid? WorkScheduleId { get; private set; }

    public string? SourceReference { get; private set; }

    public int OvertimeMinutes { get; private set; }

    public string? Notes { get; private set; }

    public static AttendanceRecord Create(
        Guid employeeId,
        DateOnly workDate,
        TimeOnly? checkInTime,
        TimeOnly? checkOutTime,
        AttendanceSourceType sourceType,
        AttendanceRecordStatus status,
        Guid? shiftId,
        Guid? workScheduleId,
        string? sourceReference,
        int overtimeMinutes,
        string? notes)
    {
        return new AttendanceRecord(
            employeeId,
            workDate,
            checkInTime,
            checkOutTime,
            sourceType,
            status,
            shiftId,
            workScheduleId,
            sourceReference,
            overtimeMinutes,
            notes);
    }

    public void UpdateDetails(
        Guid employeeId,
        DateOnly workDate,
        TimeOnly? checkInTime,
        TimeOnly? checkOutTime,
        AttendanceSourceType sourceType,
        AttendanceRecordStatus status,
        Guid? shiftId,
        Guid? workScheduleId,
        string? sourceReference,
        int overtimeMinutes,
        string? notes)
    {
        ValidateEmployeeId(employeeId);
        ValidateTimeRange(checkInTime, checkOutTime);
        ValidateOptionalId(shiftId, nameof(shiftId));
        ValidateOptionalId(workScheduleId, nameof(workScheduleId));
        ValidateOvertime(overtimeMinutes);

        EmployeeId = employeeId;
        WorkDate = workDate;
        CheckInTime = checkInTime;
        CheckOutTime = checkOutTime;
        SourceType = sourceType;
        Status = status;
        ShiftId = shiftId;
        WorkScheduleId = workScheduleId;
        SourceReference = NormalizeOptionalDisplayValue(sourceReference);
        OvertimeMinutes = overtimeMinutes;
        Notes = NormalizeOptionalDisplayValue(notes);
    }

    private static void ValidateEmployeeId(Guid employeeId)
    {
        if (employeeId == Guid.Empty)
        {
            throw new ArgumentException("Employee id is required.", nameof(employeeId));
        }
    }

    private static void ValidateTimeRange(TimeOnly? checkInTime, TimeOnly? checkOutTime)
    {
        if (checkInTime.HasValue && checkOutTime.HasValue && checkOutTime.Value < checkInTime.Value)
        {
            throw new ArgumentException("Check-out time cannot be earlier than check-in time.", nameof(checkOutTime));
        }
    }

    private static void ValidateOptionalId(Guid? id, string parameterName)
    {
        if (id.HasValue && id.Value == Guid.Empty)
        {
            throw new ArgumentException("Identifier cannot be empty.", parameterName);
        }
    }

    private static void ValidateOvertime(int overtimeMinutes)
    {
        if (overtimeMinutes < 0)
        {
            throw new ArgumentException("Overtime minutes cannot be negative.", nameof(overtimeMinutes));
        }
    }

    private static string? NormalizeOptionalDisplayValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
