namespace SMIT.HR.API.Contracts.Attendance.Shifts;

public sealed class GetShiftsRequest
{
    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 20;

    public string? Search { get; init; }

    public bool IncludeInactive { get; init; }
}
