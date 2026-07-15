using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.API.Contracts.Payroll.Wps;

public sealed record GetWpsFilesRequest(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? PayrollRunId = null,
    WpsFileStatus? Status = null,
    bool IncludeInactive = false);
