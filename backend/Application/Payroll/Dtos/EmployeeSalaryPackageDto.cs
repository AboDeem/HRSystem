namespace SMIT.HR.Application.Payroll.Dtos;

public sealed record EmployeeSalaryPackageDto(
    Guid Id,
    Guid EmployeeId,
    Guid PayrollGroupId,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo,
    bool IsActive,
    string? Notes,
    IReadOnlyCollection<EmployeeSalaryPackageComponentDto> Components,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
