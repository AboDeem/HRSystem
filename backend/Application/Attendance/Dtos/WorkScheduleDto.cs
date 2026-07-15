namespace SMIT.HR.Application.Attendance.Dtos;

public sealed record WorkScheduleDto(
    Guid Id,
    string Code,
    string NameEnglish,
    string NameArabic,
    Guid ShiftId,
    decimal ExpectedDailyHours,
    bool IsFlexible,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo,
    string? Description,
    bool IsActive,
    IReadOnlyCollection<DayOfWeek> RestDays,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
