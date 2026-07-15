using SMIT.HR.Domain.Common;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Domain.Payroll;

public sealed class SalaryComponent : AuditableEntity
{
    private SalaryComponent()
    {
    }

    private SalaryComponent(
        string code,
        string nameEnglish,
        string nameArabic,
        SalaryComponentType type,
        SalaryComponentCategory category,
        bool isFixed,
        decimal defaultAmount,
        string? description)
    {
        ValidateAmount(defaultAmount, nameof(defaultAmount));
        ValidateTypeCategory(type, category);

        Code = NormalizeCode(code);
        NameEnglish = NormalizeDisplayValue(nameEnglish);
        NameArabic = NormalizeDisplayValue(nameArabic);
        Type = type;
        Category = category;
        IsFixed = isFixed;
        DefaultAmount = defaultAmount;
        Description = NormalizeOptionalDisplayValue(description);
        IsActive = true;
    }

    public string Code { get; private set; } = string.Empty;

    public string NameEnglish { get; private set; } = string.Empty;

    public string NameArabic { get; private set; } = string.Empty;

    public SalaryComponentType Type { get; private set; }

    public SalaryComponentCategory Category { get; private set; }

    // A fixed component requires package assignments to use the component's DefaultAmount exactly.
    public bool IsFixed { get; private set; }

    // DefaultAmount is authoritative for fixed components and can later be snapshotted by PayrollRun.
    public decimal DefaultAmount { get; private set; }

    public string? Description { get; private set; }

    public bool IsActive { get; private set; }

    public static SalaryComponent Create(
        string code,
        string nameEnglish,
        string nameArabic,
        SalaryComponentType type,
        SalaryComponentCategory category,
        bool isFixed,
        decimal defaultAmount,
        string? description)
    {
        return new SalaryComponent(
            code,
            nameEnglish,
            nameArabic,
            type,
            category,
            isFixed,
            defaultAmount,
            description);
    }

    public void UpdateDetails(
        string code,
        string nameEnglish,
        string nameArabic,
        SalaryComponentType type,
        SalaryComponentCategory category,
        bool isFixed,
        decimal defaultAmount,
        string? description)
    {
        ValidateAmount(defaultAmount, nameof(defaultAmount));
        ValidateTypeCategory(type, category);

        Code = NormalizeCode(code);
        NameEnglish = NormalizeDisplayValue(nameEnglish);
        NameArabic = NormalizeDisplayValue(nameArabic);
        Type = type;
        Category = category;
        IsFixed = isFixed;
        DefaultAmount = defaultAmount;
        Description = NormalizeOptionalDisplayValue(description);
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    private static void ValidateAmount(decimal amount, string parameterName)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Salary component amounts cannot be negative.", parameterName);
        }
    }

    private static void ValidateTypeCategory(SalaryComponentType type, SalaryComponentCategory category)
    {
        var categoryRequiresDeduction = category == SalaryComponentCategory.OtherDeduction;
        if (categoryRequiresDeduction && type != SalaryComponentType.Deduction)
        {
            throw new ArgumentException("OtherDeduction components must use the Deduction type.", nameof(category));
        }

        if (!categoryRequiresDeduction && type != SalaryComponentType.Earning)
        {
            throw new ArgumentException("Allowance and salary components must use the Earning type.", nameof(category));
        }
    }

    private static string NormalizeCode(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Code is required.", nameof(value));
        }

        return value.Trim().ToUpperInvariant();
    }

    private static string NormalizeDisplayValue(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", nameof(value));
        }

        return value.Trim();
    }

    private static string? NormalizeOptionalDisplayValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
