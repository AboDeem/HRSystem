using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.Dtos;

public sealed record PayrollPeriodDto(
    Guid Id,
    string Code,
    string Name,
    DateOnly StartDate,
    DateOnly EndDate,
    PayrollPeriodStatus Status,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
