namespace SMIT.HR.API.Contracts.EmploymentContracts;

public sealed class GetEmploymentContractsRequest
{
    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 20;

    public string? Search { get; init; }

    public Guid? EmployeeId { get; init; }

    public bool IncludeInactive { get; init; }
}
