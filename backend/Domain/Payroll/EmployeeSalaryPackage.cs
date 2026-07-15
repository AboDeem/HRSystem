using SMIT.HR.Domain.Common;

namespace SMIT.HR.Domain.Payroll;

public sealed class EmployeeSalaryPackage : AuditableEntity
{
    private readonly List<EmployeeSalaryPackageComponent> _components = new();

    private EmployeeSalaryPackage()
    {
    }

    private EmployeeSalaryPackage(
        Guid employeeId,
        Guid payrollGroupId,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo,
        IEnumerable<EmployeeSalaryPackageComponent> components,
        string? notes)
    {
        ValidateRequiredId(employeeId, nameof(employeeId));
        ValidateRequiredId(payrollGroupId, nameof(payrollGroupId));
        ValidateDateRange(effectiveFrom, effectiveTo);

        EmployeeId = employeeId;
        PayrollGroupId = payrollGroupId;
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        Notes = NormalizeOptionalDisplayValue(notes);
        IsActive = true;
        ReplaceComponents(components);
    }

    public Guid EmployeeId { get; private set; }

    public Guid PayrollGroupId { get; private set; }

    public DateOnly EffectiveFrom { get; private set; }

    public DateOnly? EffectiveTo { get; private set; }

    public bool IsActive { get; private set; }

    public string? Notes { get; private set; }

    public IReadOnlyCollection<EmployeeSalaryPackageComponent> Components => _components;

    public static EmployeeSalaryPackage Create(
        Guid employeeId,
        Guid payrollGroupId,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo,
        IEnumerable<EmployeeSalaryPackageComponent> components,
        string? notes)
    {
        // PayrollRun should snapshot salary component metadata later to preserve historical component semantics.
        return new EmployeeSalaryPackage(
            employeeId,
            payrollGroupId,
            effectiveFrom,
            effectiveTo,
            components,
            notes);
    }

    public void UpdateDetails(
        Guid payrollGroupId,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo,
        bool isActive,
        IEnumerable<EmployeeSalaryPackageComponent> components,
        string? notes)
    {
        ValidateRequiredId(payrollGroupId, nameof(payrollGroupId));
        ValidateDateRange(effectiveFrom, effectiveTo);

        PayrollGroupId = payrollGroupId;
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        IsActive = isActive;
        Notes = NormalizeOptionalDisplayValue(notes);
        ReplaceComponents(components);
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    private void ReplaceComponents(IEnumerable<EmployeeSalaryPackageComponent> components)
    {
        var componentList = components.ToList();
        if (componentList.Count == 0)
        {
            throw new ArgumentException("At least one salary component is required.", nameof(components));
        }

        if (componentList.Select(component => component.SalaryComponentId).Distinct().Count() != componentList.Count)
        {
            throw new ArgumentException("Salary package components cannot be duplicated.", nameof(components));
        }

        _components.Clear();
        _components.AddRange(componentList);
    }

    private static void ValidateRequiredId(Guid value, string parameterName)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("Identifier is required.", parameterName);
        }
    }

    private static void ValidateDateRange(DateOnly effectiveFrom, DateOnly? effectiveTo)
    {
        if (effectiveTo.HasValue && effectiveTo.Value < effectiveFrom)
        {
            throw new ArgumentException("Salary package end date cannot be earlier than start date.", nameof(effectiveTo));
        }
    }

    private static string? NormalizeOptionalDisplayValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
