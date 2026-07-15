using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.Dtos;

public sealed record PayslipLineDto(
    Guid Id,
    Guid PayslipId,
    string ComponentCode,
    string ComponentNameEnglish,
    string ComponentNameArabic,
    SalaryComponentType ComponentType,
    SalaryComponentCategory ComponentCategory,
    decimal Amount,
    decimal SignedAmount,
    bool IsEarning,
    bool IsDeduction);
