using SMIT.HR.Domain.Common;

namespace SMIT.HR.Domain.Payroll;

public sealed class EmployeeSalaryPackageComponent : AuditableEntity
{
    private EmployeeSalaryPackageComponent()
    {
    }

    private EmployeeSalaryPackageComponent(Guid salaryComponentId, decimal amount)
    {
        ValidateAmount(amount);

        SalaryComponentId = salaryComponentId;
        Amount = amount;
    }

    public Guid EmployeeSalaryPackageId { get; private set; }

    public Guid SalaryComponentId { get; private set; }

    public decimal Amount { get; private set; }

    public static EmployeeSalaryPackageComponent Create(Guid salaryComponentId, decimal amount)
    {
        if (salaryComponentId == Guid.Empty)
        {
            throw new ArgumentException("Salary component is required.", nameof(salaryComponentId));
        }

        return new EmployeeSalaryPackageComponent(salaryComponentId, amount);
    }

    private static void ValidateAmount(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Assigned salary component amounts cannot be negative.", nameof(amount));
        }
    }
}
