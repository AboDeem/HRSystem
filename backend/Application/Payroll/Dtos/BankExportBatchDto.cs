using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.Dtos;

public sealed record BankExportBatchDto(
    Guid Id,
    Guid PayrollRunId,
    Guid? WpsFileId,
    Guid PayrollPeriodId,
    string PayrollPeriodCode,
    string PayrollPeriodName,
    DateOnly PayrollPeriodStartDate,
    DateOnly PayrollPeriodEndDate,
    Guid? PayrollGroupId,
    string? PayrollGroupCode,
    string? PayrollGroupNameEnglish,
    string? PayrollGroupNameArabic,
    string BatchNumber,
    string? BankName,
    string? BankCode,
    string ExportFileName,
    string ExportFormat,
    BankExportBatchStatus Status,
    DateTime GeneratedAtUtc,
    Guid? GeneratedByUserId,
    int TotalEmployees,
    decimal TotalAmount,
    string? Notes,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
