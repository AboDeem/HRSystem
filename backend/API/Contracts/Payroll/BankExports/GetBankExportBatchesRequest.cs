using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.API.Contracts.Payroll.BankExports;

public sealed record GetBankExportBatchesRequest(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? PayrollRunId = null,
    Guid? WpsFileId = null,
    BankExportBatchStatus? Status = null,
    bool IncludeInactive = false);
