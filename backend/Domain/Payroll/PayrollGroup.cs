using SMIT.HR.Domain.Common;

namespace SMIT.HR.Domain.Payroll;

public sealed class PayrollGroup : AuditableEntity
{
    private PayrollGroup()
    {
    }

    private PayrollGroup(string code, string nameEnglish, string nameArabic, string? description)
    {
        Code = NormalizeCode(code);
        NameEnglish = NormalizeDisplayValue(nameEnglish);
        NameArabic = NormalizeDisplayValue(nameArabic);
        Description = NormalizeOptionalDisplayValue(description);
        IsActive = true;
    }

    public string Code { get; private set; } = string.Empty;

    public string NameEnglish { get; private set; } = string.Empty;

    public string NameArabic { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public bool IsActive { get; private set; }

    public static PayrollGroup Create(string code, string nameEnglish, string nameArabic, string? description)
    {
        return new PayrollGroup(code, nameEnglish, nameArabic, description);
    }

    public void UpdateDetails(string code, string nameEnglish, string nameArabic, string? description)
    {
        Code = NormalizeCode(code);
        NameEnglish = NormalizeDisplayValue(nameEnglish);
        NameArabic = NormalizeDisplayValue(nameArabic);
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
