using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.API.Contracts.Payroll.SalaryComponents;

public sealed class GetSalaryComponentsRequest
{
    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 20;

    public string? Search { get; init; }

    public SalaryComponentType? Type { get; init; }

    public SalaryComponentCategory? Category { get; init; }

    public bool IncludeInactive { get; init; }
}
