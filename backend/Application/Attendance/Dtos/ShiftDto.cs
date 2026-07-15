namespace SMIT.HR.Application.Attendance.Dtos;

public sealed record ShiftDto(
    Guid Id,
    string Code,
    string NameEnglish,
    string NameArabic,
    TimeOnly StartTime,
    TimeOnly EndTime,
    int BreakMinutes,
    int GracePeriodMinutes,
    bool IsFlexible,
    string? Description,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
