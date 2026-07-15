using SMIT.HR.Application.Attendance.Dtos;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Domain.Attendance;

namespace SMIT.HR.Application.Attendance.Common;

internal static class AttendanceMappings
{
    public static ShiftDto ToDto(this Shift shift)
    {
        return new ShiftDto(
            shift.Id,
            shift.Code,
            shift.NameEnglish,
            shift.NameArabic,
            shift.StartTime,
            shift.EndTime,
            shift.BreakMinutes,
            shift.GracePeriodMinutes,
            shift.IsFlexible,
            shift.Description,
            shift.IsActive,
            shift.CreatedAtUtc,
            shift.ModifiedAtUtc);
    }

    public static WorkScheduleDto ToDto(this WorkSchedule schedule)
    {
        return new WorkScheduleDto(
            schedule.Id,
            schedule.Code,
            schedule.NameEnglish,
            schedule.NameArabic,
            schedule.ShiftId,
            schedule.ExpectedDailyHours,
            schedule.IsFlexible,
            schedule.EffectiveFrom,
            schedule.EffectiveTo,
            schedule.Description,
            schedule.IsActive,
            schedule.RestDays.Select(day => day.DayOfWeek).OrderBy(day => day).ToArray(),
            schedule.CreatedAtUtc,
            schedule.ModifiedAtUtc);
    }

    public static AttendanceRecordDto ToDto(this AttendanceRecord record)
    {
        return new AttendanceRecordDto(
            record.Id,
            record.EmployeeId,
            record.WorkDate,
            record.CheckInTime,
            record.CheckOutTime,
            record.SourceType,
            record.Status,
            record.ShiftId,
            record.WorkScheduleId,
            record.SourceReference,
            record.OvertimeMinutes,
            record.Notes,
            record.CreatedAtUtc,
            record.ModifiedAtUtc);
    }

    public static AttendanceJustificationDto ToDto(this AttendanceJustification justification)
    {
        return new AttendanceJustificationDto(
            justification.Id,
            justification.EmployeeId,
            justification.AttendanceRecordId,
            justification.WorkDate,
            justification.JustificationType,
            justification.Reason,
            justification.Notes,
            justification.Status,
            justification.CreatedAtUtc,
            justification.ModifiedAtUtc);
    }

    public static PagedResult<ShiftDto> ToDtoResult(this PagedResult<Shift> shifts)
    {
        return new PagedResult<ShiftDto>(
            shifts.Items.Select(ToDto).ToArray(),
            shifts.TotalCount,
            shifts.PageNumber,
            shifts.PageSize);
    }

    public static PagedResult<WorkScheduleDto> ToDtoResult(this PagedResult<WorkSchedule> schedules)
    {
        return new PagedResult<WorkScheduleDto>(
            schedules.Items.Select(ToDto).ToArray(),
            schedules.TotalCount,
            schedules.PageNumber,
            schedules.PageSize);
    }

    public static PagedResult<AttendanceRecordDto> ToDtoResult(this PagedResult<AttendanceRecord> records)
    {
        return new PagedResult<AttendanceRecordDto>(
            records.Items.Select(ToDto).ToArray(),
            records.TotalCount,
            records.PageNumber,
            records.PageSize);
    }

    public static PagedResult<AttendanceJustificationDto> ToDtoResult(
        this PagedResult<AttendanceJustification> justifications)
    {
        return new PagedResult<AttendanceJustificationDto>(
            justifications.Items.Select(ToDto).ToArray(),
            justifications.TotalCount,
            justifications.PageNumber,
            justifications.PageSize);
    }
}
