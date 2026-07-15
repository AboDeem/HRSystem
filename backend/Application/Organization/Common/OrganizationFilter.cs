namespace SMIT.HR.Application.Organization.Common;

public sealed record OrganizationFilter(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    bool IncludeInactive = false);
