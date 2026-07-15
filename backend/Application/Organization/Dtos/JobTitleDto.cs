namespace SMIT.HR.Application.Organization.Dtos;

public sealed record JobTitleDto(
    Guid Id,
    string Code,
    string NameEnglish,
    string NameArabic,
    string? Description,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
