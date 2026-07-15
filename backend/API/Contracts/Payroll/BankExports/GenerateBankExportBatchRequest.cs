namespace SMIT.HR.API.Contracts.Payroll.BankExports;

public sealed record GenerateBankExportBatchRequest(
    Guid? WpsFileId = null,
    string? BankName = null,
    string? BankCode = null,
    string? Notes = null);
