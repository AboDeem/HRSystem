using SMIT.HR.Domain.Employees.Enums;

namespace SMIT.HR.Application.Payroll.Dtos;

public sealed record WpsFileLineDto(
    Guid Id,
    Guid WpsFileId,
    Guid EmployeeId,
    string EmployeeNumber,
    string EmployeeNameEnglish,
    string EmployeeNameArabic,
    DocumentType IdentityDocumentType,
    string IdentityDocumentNumber,
    string BankName,
    string Iban,
    decimal NetSalary,
    decimal BasicSalary,
    decimal HousingAllowance,
    decimal TotalEarnings,
    decimal TotalDeductions,
    DateOnly PayrollPeriodStartDate,
    DateOnly PayrollPeriodEndDate,
    string? Notes,
    string? ValidationErrors);
