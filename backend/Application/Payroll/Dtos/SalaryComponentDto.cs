using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.Dtos;

public sealed record SalaryComponentDto(
    Guid Id,
    string Code,
    string NameEnglish,
    string NameArabic,
    SalaryComponentType Type,
    SalaryComponentCategory Category,
    bool IsFixed,
    decimal DefaultAmount,
    string? Description,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
