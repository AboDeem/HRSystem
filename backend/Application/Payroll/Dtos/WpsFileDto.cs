using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.Dtos;

public sealed record WpsFileDto(
    Guid Id,
    Guid PayrollRunId,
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
    string ExportFileName,
    string ExportFormat,
    WpsFileStatus Status,
    DateTime GeneratedAtUtc,
    Guid? GeneratedByUserId,
    int TotalEmployees,
    decimal TotalAmount,
    string? Notes,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
