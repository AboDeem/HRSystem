namespace SMIT.HR.API.Contracts.Attendance.WorkSchedules;

public sealed class CreateWorkScheduleRequest
{
    public string Code { get; init; } = string.Empty;

    public string NameEnglish { get; init; } = string.Empty;

    public string NameArabic { get; init; } = string.Empty;

    public Guid ShiftId { get; init; }

    public decimal ExpectedDailyHours { get; init; }

    public bool IsFlexible { get; init; }

    public DateOnly EffectiveFrom { get; init; }

    public DateOnly? EffectiveTo { get; init; }

    public string? Description { get; init; }

    public IReadOnlyCollection<DayOfWeek> RestDays { get; init; } = [];
}
