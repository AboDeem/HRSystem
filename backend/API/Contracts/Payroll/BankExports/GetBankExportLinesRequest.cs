namespace SMIT.HR.API.Contracts.Payroll.BankExports;

public sealed record GetBankExportLinesRequest(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null);
