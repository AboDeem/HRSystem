using SMIT.HR.Domain.Common;

namespace SMIT.HR.Domain.Leave;

public sealed class Holiday : AuditableEntity
{
    private Holiday()
    {
    }

    private Holiday(string code, string nameEnglish, string nameArabic, DateOnly date, string? description)
    {
        Code = NormalizeCode(code);
        NameEnglish = NormalizeDisplayValue(nameEnglish);
        NameArabic = NormalizeDisplayValue(nameArabic);
        Date = date;
        Description = NormalizeOptionalDisplayValue(description);
        IsActive = true;
    }

    public string Code { get; private set; } = string.Empty;
    public string NameEnglish { get; private set; } = string.Empty;
    public string NameArabic { get; private set; } = string.Empty;
    public DateOnly Date { get; private set; }
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }

    public static Holiday Create(
        string code,
        string nameEnglish,
        string nameArabic,
        DateOnly date,
        string? description)
    {
        return new Holiday(code, nameEnglish, nameArabic, date, description);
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
