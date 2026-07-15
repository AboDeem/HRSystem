using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.API.Contracts.Payroll.PayrollPeriods;

public sealed record GetPayrollPeriodsRequest(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    PayrollPeriodStatus? Status = null);
