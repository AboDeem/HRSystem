using SMIT.HR.Domain.Common;

namespace SMIT.HR.Domain.Organization;

public sealed class Branch : AuditableEntity
{
    private Branch()
    {
    }

    private Branch(string code, string nameEnglish, string nameArabic, string city, string? address)
    {
        Code = NormalizeCode(code);
        NameEnglish = NormalizeDisplayValue(nameEnglish);
        NameArabic = NormalizeDisplayValue(nameArabic);
        City = NormalizeDisplayValue(city);
        Address = NormalizeOptionalDisplayValue(address);
        IsActive = true;
    }

    public string Code { get; private set; } = string.Empty;

    public string NameEnglish { get; private set; } = string.Empty;

    public string NameArabic { get; private set; } = string.Empty;

    public string City { get; private set; } = string.Empty;

    public string? Address { get; private set; }

    public bool IsActive { get; private set; }

    public static Branch Create(string code, string nameEnglish, string nameArabic, string city, string? address)
    {
        return new Branch(code, nameEnglish, nameArabic, city, address);
    }

    public void UpdateDetails(string code, string nameEnglish, string nameArabic, string city, string? address)
    {
        Code = NormalizeCode(code);
        NameEnglish = NormalizeDisplayValue(nameEnglish);
        NameArabic = NormalizeDisplayValue(nameArabic);
        City = NormalizeDisplayValue(city);
        Address = NormalizeOptionalDisplayValue(address);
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
