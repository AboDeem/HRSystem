using SMIT.HR.Domain.Common;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Domain.Payroll.Payslips;

public sealed class PayslipLine : AuditableEntity
{
    private PayslipLine()
    {
    }

    private PayslipLine(
        string componentCode,
        string componentNameEnglish,
        string componentNameArabic,
        SalaryComponentType componentType,
        SalaryComponentCategory componentCategory,
        decimal amount,
        decimal signedAmount,
        bool isEarning,
        bool isDeduction)
    {
        ValidateAmount(amount);
        ValidateSignedAmount(amount, signedAmount, isEarning, isDeduction);

        ComponentCode = NormalizeCode(componentCode);
        ComponentNameEnglish = NormalizeDisplayValue(componentNameEnglish, nameof(componentNameEnglish));
        ComponentNameArabic = NormalizeDisplayValue(componentNameArabic, nameof(componentNameArabic));
        ComponentType = componentType;
        ComponentCategory = componentCategory;
        Amount = amount;
        SignedAmount = signedAmount;
        IsEarning = isEarning;
        IsDeduction = isDeduction;
    }

    public Guid PayslipId { get; private set; }

    public string ComponentCode { get; private set; } = string.Empty;

    public string ComponentNameEnglish { get; private set; } = string.Empty;

    public string ComponentNameArabic { get; private set; } = string.Empty;

    public SalaryComponentType ComponentType { get; private set; }

    public SalaryComponentCategory ComponentCategory { get; private set; }

    public decimal Amount { get; private set; }

    public decimal SignedAmount { get; private set; }

    public bool IsEarning { get; private set; }

    public bool IsDeduction { get; private set; }

    public static PayslipLine Create(
        string componentCode,
        string componentNameEnglish,
        string componentNameArabic,
        SalaryComponentType componentType,
        SalaryComponentCategory componentCategory,
        decimal amount,
        decimal signedAmount,
        bool isEarning,
        bool isDeduction)
    {
        return new PayslipLine(
            componentCode,
            componentNameEnglish,
            componentNameArabic,
            componentType,
            componentCategory,
            amount,
            signedAmount,
            isEarning,
            isDeduction);
    }

    private static void ValidateAmount(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Payslip line amount must be zero or greater.", nameof(amount));
        }
    }

    private static void ValidateSignedAmount(
        decimal amount,
        decimal signedAmount,
        bool isEarning,
        bool isDeduction)
    {
        if (isEarning == isDeduction)
        {
            throw new ArgumentException("Payslip line must be either an earning or a deduction.");
        }

        var expectedSignedAmount = isDeduction ? -amount : amount;
        if (signedAmount != expectedSignedAmount)
        {
            throw new ArgumentException("Payslip line signed amount is not consistent with earning/deduction semantics.", nameof(signedAmount));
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

    private static string NormalizeDisplayValue(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Component name is required.", parameterName);
        }

        return value.Trim();
    }
}
