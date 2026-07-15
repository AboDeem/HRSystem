namespace SMIT.HR.API.Contracts.Leave.Holidays;

public sealed record CreateHolidayRequest(
    string Code,
    string NameEnglish,
    string NameArabic,
    DateOnly Date,
    string? Description);
