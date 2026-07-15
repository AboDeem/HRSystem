using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.Common;

public sealed record PayrollPeriodFilter(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    PayrollPeriodStatus? Status = null);

public sealed record PayrollRunFilter(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? PayrollPeriodId = null,
    Guid? PayrollGroupId = null,
    PayrollRunStatus? Status = null);

public sealed record PayrollRunEmployeeFilter(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null);

public sealed record PayrollRunLineFilter(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null);

public sealed record PayslipFilter(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? PayrollRunId = null,
    Guid? EmployeeId = null);

public sealed record WpsFileFilter(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? PayrollRunId = null,
    WpsFileStatus? Status = null,
    bool IncludeInactive = false);

public sealed record WpsFileLineFilter(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null);

public sealed record BankExportBatchFilter(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? PayrollRunId = null,
    Guid? WpsFileId = null,
    BankExportBatchStatus? Status = null,
    bool IncludeInactive = false);

public sealed record BankExportLineFilter(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null);
