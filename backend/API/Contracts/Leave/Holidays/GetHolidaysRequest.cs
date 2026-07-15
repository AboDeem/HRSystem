namespace SMIT.HR.API.Contracts.Leave.Holidays;

public sealed record GetHolidaysRequest(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    int? Year = null,
    bool IncludeInactive = false);
