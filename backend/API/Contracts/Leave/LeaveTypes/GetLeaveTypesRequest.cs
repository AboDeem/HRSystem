using SMIT.HR.Domain.Leave.Enums;

namespace SMIT.HR.API.Contracts.Leave.LeaveTypes;

public sealed record GetLeaveTypesRequest(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    LeaveCategory? Category = null,
    bool IncludeInactive = false);
