using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.Dtos;

public sealed record PayrollRunLineDto(
    Guid Id,
    Guid PayrollRunEmployeeId,
    Guid SalaryComponentId,
    string ComponentCode,
    string ComponentNameEnglish,
    string ComponentNameArabic,
    SalaryComponentType ComponentType,
    SalaryComponentCategory ComponentCategory,
    bool IsEarning,
    bool IsDeduction,
    decimal Amount,
    decimal SignedAmount);
