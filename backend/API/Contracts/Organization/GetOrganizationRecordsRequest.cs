namespace SMIT.HR.API.Contracts.Organization;

public sealed class GetOrganizationRecordsRequest
{
    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 20;

    public string? Search { get; init; }

    public bool IncludeInactive { get; init; }
}
