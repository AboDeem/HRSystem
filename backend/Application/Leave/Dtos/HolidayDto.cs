namespace SMIT.HR.Application.Leave.Dtos;

public sealed record HolidayDto(
    Guid Id,
    string Code,
    string NameEnglish,
    string NameArabic,
    DateOnly Date,
    string? Description,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
