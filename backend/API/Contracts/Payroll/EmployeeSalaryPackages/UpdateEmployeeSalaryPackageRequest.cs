namespace SMIT.HR.API.Contracts.Payroll.EmployeeSalaryPackages;

public sealed class UpdateEmployeeSalaryPackageRequest
{
    public Guid EmployeeId { get; init; }

    public Guid PayrollGroupId { get; init; }

    public DateOnly EffectiveFrom { get; init; }

    public DateOnly? EffectiveTo { get; init; }

    public bool IsActive { get; init; } = true;

    public IReadOnlyCollection<EmployeeSalaryPackageComponentRequest> Components { get; init; }
        = Array.Empty<EmployeeSalaryPackageComponentRequest>();

    public string? Notes { get; init; }
}
