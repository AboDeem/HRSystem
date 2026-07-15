namespace SMIT.HR.Application.Organization.Dtos;

public sealed record BranchDto(
    Guid Id,
    string Code,
    string NameEnglish,
    string NameArabic,
    string City,
    string? Address,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
