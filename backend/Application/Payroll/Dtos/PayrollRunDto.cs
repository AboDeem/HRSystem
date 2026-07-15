using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.Dtos;

public sealed record PayrollRunDto(
    Guid Id,
    Guid PayrollPeriodId,
    Guid? PayrollGroupId,
    PayrollRunStatus Status,
    DateTime? CalculatedAtUtc,
    DateTime? FinalizedAtUtc,
    string? Notes,
    int EmployeeCount,
    decimal TotalEarnings,
    decimal TotalDeductions,
    decimal NetPay,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
