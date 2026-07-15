using SMIT.HR.Domain.Common;
using SMIT.HR.Domain.Leave.Enums;

namespace SMIT.HR.Domain.Leave;

public sealed class LeaveType : AuditableEntity
{
    private LeaveType()
    {
    }

    private LeaveType(
        string code,
        string nameEnglish,
        string nameArabic,
        LeaveCategory category,
        bool isPaid,
        bool requiresBalance,
        bool allowNegativeBalance,
        decimal maxNegativeBalanceDays,
        string? description)
    {
        UpdateDetails(
            code,
            nameEnglish,
            nameArabic,
            category,
            isPaid,
            requiresBalance,
            allowNegativeBalance,
            maxNegativeBalanceDays,
            description);
        IsActive = true;
    }

    public string Code { get; private set; } = string.Empty;
    public string NameEnglish { get; private set; } = string.Empty;
    public string NameArabic { get; private set; } = string.Empty;
    public LeaveCategory Category { get; private set; }
    public bool IsPaid { get; private set; }
    public bool RequiresBalance { get; private set; }
    public bool AllowNegativeBalance { get; private set; }
    public decimal MaxNegativeBalanceDays { get; private set; }
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }

    public static LeaveType Create(
        string code,
        string nameEnglish,
        string nameArabic,
        LeaveCategory category,
        bool isPaid,
        bool requiresBalance,
        bool allowNegativeBalance,
        decimal maxNegativeBalanceDays,
        string? description)
    {
        return new LeaveType(
            code,
            nameEnglish,
            nameArabic,
            category,
            isPaid,
            requiresBalance,
            allowNegativeBalance,
            maxNegativeBalanceDays,
            description);
    }

    public void UpdateDetails(
        string code,
        string nameEnglish,
        string nameArabic,
        LeaveCategory category,
        bool isPaid,
        bool requiresBalance,
        bool allowNegativeBalance,
        decimal maxNegativeBalanceDays,
        string? description)
    {
        if (maxNegativeBalanceDays < 0)
        {
            throw new ArgumentException("Maximum negative balance days cannot be negative.", nameof(maxNegativeBalanceDays));
        }

        Code = NormalizeCode(code);
        NameEnglish = NormalizeDisplayValue(nameEnglish);
        NameArabic = NormalizeDisplayValue(nameArabic);
        Category = category;
        IsPaid = isPaid;
        RequiresBalance = requiresBalance;
        AllowNegativeBalance = allowNegativeBalance;
        MaxNegativeBalanceDays = allowNegativeBalance ? maxNegativeBalanceDays : 0;
        Description = NormalizeOptionalDisplayValue(description);
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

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
