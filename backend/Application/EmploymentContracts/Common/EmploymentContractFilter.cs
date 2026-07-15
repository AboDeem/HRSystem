namespace SMIT.HR.Application.EmploymentContracts.Common;

public sealed record EmploymentContractFilter(
    int PageNumber,
    int PageSize,
    string? Search = null,
    Guid? EmployeeId = null,
    bool IncludeInactive = false);
