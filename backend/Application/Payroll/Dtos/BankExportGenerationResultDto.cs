namespace SMIT.HR.Application.Payroll.Dtos;

public sealed record BankExportGenerationResultDto(
    Guid PayrollRunId,
    bool Created,
    bool ExistingReturned,
    BankExportBatchDto BankExportBatch);
