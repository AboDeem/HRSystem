using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.API.Contracts.Payroll.PayrollRuns;

public sealed record GetPayrollRunsRequest(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? PayrollPeriodId = null,
    Guid? PayrollGroupId = null,
    PayrollRunStatus? Status = null);
