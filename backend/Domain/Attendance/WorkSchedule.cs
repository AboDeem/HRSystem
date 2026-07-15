using SMIT.HR.Domain.Common;

namespace SMIT.HR.Domain.Attendance;

public sealed class WorkSchedule : AuditableEntity
{
    private readonly List<WorkScheduleRestDay> _restDays = [];

    private WorkSchedule()
    {
    }

    private WorkSchedule(
        string code,
        string nameEnglish,
        string nameArabic,
        Guid shiftId,
        decimal expectedDailyHours,
        bool isFlexible,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo,
        string? description,
        IEnumerable<DayOfWeek> restDays)
    {
        UpdateDetails(
            code,
            nameEnglish,
            nameArabic,
            shiftId,
            expectedDailyHours,
            isFlexible,
            effectiveFrom,
            effectiveTo,
            description,
            restDays);

        IsActive = true;
    }

    public string Code { get; private set; } = string.Empty;

    public string NameEnglish { get; private set; } = string.Empty;

    public string NameArabic { get; private set; } = string.Empty;

    public Guid ShiftId { get; private set; }

    public decimal ExpectedDailyHours { get; private set; }

    public bool IsFlexible { get; private set; }

    public DateOnly EffectiveFrom { get; private set; }

    public DateOnly? EffectiveTo { get; private set; }

    public string? Description { get; private set; }

    public bool IsActive { get; private set; }

    public IReadOnlyCollection<WorkScheduleRestDay> RestDays => _restDays.AsReadOnly();

    public static WorkSchedule Create(
        string code,
        string nameEnglish,
        string nameArabic,
        Guid shiftId,
        decimal expectedDailyHours,
        bool isFlexible,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo,
        string? description,
        IEnumerable<DayOfWeek> restDays)
    {
        return new WorkSchedule(
            code,
            nameEnglish,
            nameArabic,
            shiftId,
            expectedDailyHours,
            isFlexible,
            effectiveFrom,
            effectiveTo,
            description,
            restDays);
    }

    public void UpdateDetails(
        string code,
        string nameEnglish,
        string nameArabic,
        Guid shiftId,
        decimal expectedDailyHours,
        bool isFlexible,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo,
        string? description,
        IEnumerable<DayOfWeek> restDays)
    {
        ValidateShiftId(shiftId);
        ValidateScheduleDates(effectiveFrom, effectiveTo);
        ValidateExpectedDailyHours(expectedDailyHours);

        Code = NormalizeCode(code);
        NameEnglish = NormalizeDisplayValue(nameEnglish);
        NameArabic = NormalizeDisplayValue(nameArabic);
        ShiftId = shiftId;
        ExpectedDailyHours = expectedDailyHours;
        IsFlexible = isFlexible;
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        Description = NormalizeOptionalDisplayValue(description);

        ReplaceRestDays(restDays);
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    private void ReplaceRestDays(IEnumerable<DayOfWeek> restDays)
    {
        var distinctRestDays = restDays.Distinct().OrderBy(day => day).ToArray();

        _restDays.Clear();
        _restDays.AddRange(distinctRestDays.Select(day => WorkScheduleRestDay.Create(Id, day)));
    }

    private static void ValidateShiftId(Guid shiftId)
    {
        if (shiftId == Guid.Empty)
        {
            throw new ArgumentException("Shift id is required.", nameof(shiftId));
        }
    }

    private static void ValidateScheduleDates(DateOnly effectiveFrom, DateOnly? effectiveTo)
    {
        if (effectiveTo.HasValue && effectiveTo.Value < effectiveFrom)
        {
            throw new ArgumentException("Schedule effective end date cannot be earlier than start date.", nameof(effectiveTo));
        }
    }

    private static void ValidateExpectedDailyHours(decimal expectedDailyHours)
    {
        if (expectedDailyHours <= 0 || expectedDailyHours > 24)
        {
            throw new ArgumentException("Expected daily hours must be greater than zero and not more than 24.", nameof(expectedDailyHours));
        }
    }

    private static string NormalizeCode(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Code is required.", nameof(value));
        }

        return value.Trim().ToUpperInvariant();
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
