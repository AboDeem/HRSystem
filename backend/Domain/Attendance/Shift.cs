using SMIT.HR.Domain.Common;

namespace SMIT.HR.Domain.Attendance;

public sealed class Shift : AuditableEntity
{
    private Shift()
    {
    }

    private Shift(
        string code,
        string nameEnglish,
        string nameArabic,
        TimeOnly startTime,
        TimeOnly endTime,
        int breakMinutes,
        int gracePeriodMinutes,
        bool isFlexible,
        string? description)
    {
        UpdateDetails(
            code,
            nameEnglish,
            nameArabic,
            startTime,
            endTime,
            breakMinutes,
            gracePeriodMinutes,
            isFlexible,
            description);

        IsActive = true;
    }

    public string Code { get; private set; } = string.Empty;

    public string NameEnglish { get; private set; } = string.Empty;

    public string NameArabic { get; private set; } = string.Empty;

    public TimeOnly StartTime { get; private set; }

    public TimeOnly EndTime { get; private set; }

    public int BreakMinutes { get; private set; }

    public int GracePeriodMinutes { get; private set; }

    public bool IsFlexible { get; private set; }

    public string? Description { get; private set; }

    public bool IsActive { get; private set; }

    public static Shift Create(
        string code,
        string nameEnglish,
        string nameArabic,
        TimeOnly startTime,
        TimeOnly endTime,
        int breakMinutes,
        int gracePeriodMinutes,
        bool isFlexible,
        string? description)
    {
        return new Shift(
            code,
            nameEnglish,
            nameArabic,
            startTime,
            endTime,
            breakMinutes,
            gracePeriodMinutes,
            isFlexible,
            description);
    }

    public void UpdateDetails(
        string code,
        string nameEnglish,
        string nameArabic,
        TimeOnly startTime,
        TimeOnly endTime,
        int breakMinutes,
        int gracePeriodMinutes,
        bool isFlexible,
        string? description)
    {
        ValidateTimeRange(startTime, endTime, breakMinutes);

        if (gracePeriodMinutes < 0)
        {
            throw new ArgumentException("Grace period minutes cannot be negative.", nameof(gracePeriodMinutes));
        }

        Code = NormalizeCode(code);
        NameEnglish = NormalizeDisplayValue(nameEnglish);
        NameArabic = NormalizeDisplayValue(nameArabic);
        StartTime = startTime;
        EndTime = endTime;
        BreakMinutes = breakMinutes;
        GracePeriodMinutes = gracePeriodMinutes;
        IsFlexible = isFlexible;
        Description = NormalizeOptionalDisplayValue(description);
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    private static void ValidateTimeRange(TimeOnly startTime, TimeOnly endTime, int breakMinutes)
    {
        if (endTime <= startTime)
        {
            throw new ArgumentException("Shift end time must be later than start time.", nameof(endTime));
        }

        if (breakMinutes < 0)
        {
            throw new ArgumentException("Break minutes cannot be negative.", nameof(breakMinutes));
        }

        var workingMinutes = (int)(endTime - startTime).TotalMinutes;
        if (breakMinutes >= workingMinutes)
        {
            throw new ArgumentException("Break minutes must be less than total shift duration.", nameof(breakMinutes));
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
