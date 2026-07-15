using SMIT.HR.Domain.Common;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Domain.Payroll.PayrollRuns;

public sealed class PayrollRunLine : AuditableEntity
{
    private PayrollRunLine()
    {
    }

    private PayrollRunLine(
        Guid salaryComponentId,
        string componentCode,
        string componentNameEnglish,
        string componentNameArabic,
        SalaryComponentType componentType,
        SalaryComponentCategory componentCategory,
        decimal amount)
    {
        ValidateRequiredId(salaryComponentId, nameof(salaryComponentId));
        ValidateAmount(amount);

        SalaryComponentId = salaryComponentId;
        ComponentCode = NormalizeCode(componentCode);
        ComponentNameEnglish = NormalizeDisplayValue(componentNameEnglish);
        ComponentNameArabic = NormalizeDisplayValue(componentNameArabic);
        ComponentType = componentType;
        ComponentCategory = componentCategory;
        IsEarning = componentType == SalaryComponentType.Earning;
        IsDeduction = componentType == SalaryComponentType.Deduction;
        Amount = amount;
    }

    public Guid PayrollRunEmployeeId { get; private set; }

    public Guid SalaryComponentId { get; private set; }

    public string ComponentCode { get; private set; } = string.Empty;

    public string ComponentNameEnglish { get; private set; } = string.Empty;

    public string ComponentNameArabic { get; private set; } = string.Empty;

    public SalaryComponentType ComponentType { get; private set; }

    public SalaryComponentCategory ComponentCategory { get; private set; }

    public bool IsEarning { get; private set; }

    public bool IsDeduction { get; private set; }

    public decimal Amount { get; private set; }

    public decimal SignedAmount => ComponentType == SalaryComponentType.Deduction ? -Amount : Amount;

    public static PayrollRunLine Create(
        Guid salaryComponentId,
        string componentCode,
        string componentNameEnglish,
        string componentNameArabic,
        SalaryComponentType componentType,
        SalaryComponentCategory componentCategory,
        decimal amount)
    {
        return new PayrollRunLine(
            salaryComponentId,
            componentCode,
            componentNameEnglish,
            componentNameArabic,
            componentType,
            componentCategory,
            amount);
    }

    private static void ValidateRequiredId(Guid value, string parameterName)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("Identifier is required.", parameterName);
        }
    }

    private static void ValidateAmount(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Payroll line amount must be zero or greater.", nameof(amount));
        }
    }

    private static string NormalizeCode(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Component code is required.", nameof(value));
        }

        return value.Trim().ToUpperInvariant();
    }

    private static string NormalizeDisplayValue(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Component name is required.", nameof(value));
        }

        return value.Trim();
    }
}
