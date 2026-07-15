namespace SMIT.HR.API.Contracts.Attendance.Shifts;

public sealed class CreateShiftRequest
{
    public string Code { get; init; } = string.Empty;

    public string NameEnglish { get; init; } = string.Empty;

    public string NameArabic { get; init; } = string.Empty;

    public TimeOnly StartTime { get; init; }

    public TimeOnly EndTime { get; init; }

    public int BreakMinutes { get; init; }

    public int GracePeriodMinutes { get; init; }

    public bool IsFlexible { get; init; }

    public string? Description { get; init; }
}
