namespace SMIT.HR.API.Contracts.Payroll.EmployeeSalaryPackages;

public sealed class CreateEmployeeSalaryPackageRequest
{
    public Guid EmployeeId { get; init; }

    public Guid PayrollGroupId { get; init; }

    public DateOnly EffectiveFrom { get; init; }

    public DateOnly? EffectiveTo { get; init; }

    public IReadOnlyCollection<EmployeeSalaryPackageComponentRequest> Components { get; init; }
        = Array.Empty<EmployeeSalaryPackageComponentRequest>();

    public string? Notes { get; init; }
}
