using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.API.Contracts.Payroll.SalaryComponents;

public sealed class CreateSalaryComponentRequest
{
    public string Code { get; init; } = string.Empty;

    public string NameEnglish { get; init; } = string.Empty;

    public string NameArabic { get; init; } = string.Empty;

    public SalaryComponentType Type { get; init; }

    public SalaryComponentCategory Category { get; init; }

    public bool IsFixed { get; init; }

    public decimal DefaultAmount { get; init; }

    public string? Description { get; init; }
}
