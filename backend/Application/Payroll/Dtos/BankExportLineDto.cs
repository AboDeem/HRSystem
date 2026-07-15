namespace SMIT.HR.Application.Payroll.Dtos;

public sealed record BankExportLineDto(
    Guid Id,
    Guid BankExportBatchId,
    Guid EmployeeId,
    string EmployeeNumber,
    string EmployeeNameEnglish,
    string EmployeeNameArabic,
    string BankName,
    string Iban,
    decimal NetSalary,
    DateOnly PayrollPeriodStartDate,
    DateOnly PayrollPeriodEndDate,
    string PaymentReference,
    string? Notes,
    string? ValidationErrors);
