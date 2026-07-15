namespace SMIT.HR.Application.Payroll.Dtos;

public sealed record PayrollGroupDto(
    Guid Id,
    string Code,
    string NameEnglish,
    string NameArabic,
    string? Description,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
