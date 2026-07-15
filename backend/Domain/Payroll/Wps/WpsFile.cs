using SMIT.HR.Domain.Common;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Domain.Payroll.Wps;

public sealed class WpsFile : AuditableEntity
{
    private readonly List<WpsFileLine> _lines = new();

    private WpsFile()
    {
    }

    private WpsFile(
        Guid payrollRunId,
        Guid payrollPeriodId,
        string payrollPeriodCode,
        string payrollPeriodName,
        DateOnly payrollPeriodStartDate,
        DateOnly payrollPeriodEndDate,
        Guid? payrollGroupId,
        string? payrollGroupCode,
        string? payrollGroupNameEnglish,
        string? payrollGroupNameArabic,
        string batchNumber,
        string exportFileName,
        string exportFormat,
        DateTime generatedAtUtc,
        Guid? generatedByUserId,
        string? notes,
        IEnumerable<WpsFileLine> lines)
    {
        ValidateRequiredId(payrollRunId, nameof(payrollRunId));
        ValidateRequiredId(payrollPeriodId, nameof(payrollPeriodId));

        PayrollRunId = payrollRunId;
        PayrollPeriodId = payrollPeriodId;
        PayrollPeriodCode = NormalizeCode(payrollPeriodCode, nameof(payrollPeriodCode));
        PayrollPeriodName = NormalizeDisplayValue(payrollPeriodName, nameof(payrollPeriodName));
        PayrollPeriodStartDate = payrollPeriodStartDate;
        PayrollPeriodEndDate = payrollPeriodEndDate;
        PayrollGroupId = payrollGroupId;
        PayrollGroupCode = NormalizeOptionalCode(payrollGroupCode);
        PayrollGroupNameEnglish = NormalizeOptionalDisplayValue(payrollGroupNameEnglish);
        PayrollGroupNameArabic = NormalizeOptionalDisplayValue(payrollGroupNameArabic);
        BatchNumber = NormalizeCode(batchNumber, nameof(batchNumber));
        ExportFileName = NormalizeDisplayValue(exportFileName, nameof(exportFileName));
        ExportFormat = NormalizeCode(exportFormat, nameof(exportFormat));
        Status = WpsFileStatus.Generated;
        GeneratedAtUtc = generatedAtUtc;
        GeneratedByUserId = generatedByUserId;
        Notes = NormalizeOptionalDisplayValue(notes);
        IsActive = true;
        ReplaceLines(lines);
    }

    public Guid PayrollRunId { get; private set; }

    public Guid PayrollPeriodId { get; private set; }

    public string PayrollPeriodCode { get; private set; } = string.Empty;

    public string PayrollPeriodName { get; private set; } = string.Empty;

    public DateOnly PayrollPeriodStartDate { get; private set; }

    public DateOnly PayrollPeriodEndDate { get; private set; }

    public Guid? PayrollGroupId { get; private set; }

    public string? PayrollGroupCode { get; private set; }

    public string? PayrollGroupNameEnglish { get; private set; }

    public string? PayrollGroupNameArabic { get; private set; }

    public string BatchNumber { get; private set; } = string.Empty;

    public string ExportFileName { get; private set; } = string.Empty;

    public string ExportFormat { get; private set; } = string.Empty;

    public WpsFileStatus Status { get; private set; }

    public DateTime GeneratedAtUtc { get; private set; }

    public Guid? GeneratedByUserId { get; private set; }

    public int TotalEmployees { get; private set; }

    public decimal TotalAmount { get; private set; }

    public string? Notes { get; private set; }

    public bool IsActive { get; private set; }

    public IReadOnlyCollection<WpsFileLine> Lines => _lines;

    public static WpsFile Create(
        Guid payrollRunId,
        Guid payrollPeriodId,
        string payrollPeriodCode,
        string payrollPeriodName,
        DateOnly payrollPeriodStartDate,
        DateOnly payrollPeriodEndDate,
        Guid? payrollGroupId,
        string? payrollGroupCode,
        string? payrollGroupNameEnglish,
        string? payrollGroupNameArabic,
        string batchNumber,
        string exportFileName,
        string exportFormat,
        DateTime generatedAtUtc,
        Guid? generatedByUserId,
        string? notes,
        IEnumerable<WpsFileLine> lines)
    {
        return new WpsFile(
            payrollRunId,
            payrollPeriodId,
            payrollPeriodCode,
            payrollPeriodName,
            payrollPeriodStartDate,
            payrollPeriodEndDate,
            payrollGroupId,
            payrollGroupCode,
            payrollGroupNameEnglish,
            payrollGroupNameArabic,
            batchNumber,
            exportFileName,
            exportFormat,
            generatedAtUtc,
            generatedByUserId,
            notes,
            lines);
    }

    public void MarkDownloaded()
    {
        if (Status == WpsFileStatus.Cancelled)
        {
            throw new InvalidOperationException("Cancelled WPS files cannot be marked as downloaded.");
        }

        Status = WpsFileStatus.Downloaded;
    }

    public void Cancel()
    {
        if (Status == WpsFileStatus.Downloaded)
        {
            throw new InvalidOperationException("Downloaded WPS files cannot be cancelled.");
        }

        Status = WpsFileStatus.Cancelled;
        IsActive = false;
    }

    private void ReplaceLines(IEnumerable<WpsFileLine> lines)
    {
        var lineList = lines.ToList();
        if (lineList.Count == 0)
        {
            throw new ArgumentException("WPS file requires at least one line.", nameof(lines));
        }

        _lines.Clear();
        _lines.AddRange(lineList);
        TotalEmployees = lineList.Count;
        TotalAmount = lineList.Sum(line => line.NetSalary);
    }

    private static void ValidateRequiredId(Guid value, string parameterName)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("Identifier is required.", parameterName);
        }
    }

    private static string NormalizeCode(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", parameterName);
        }

        return value.Trim().ToUpperInvariant();
    }

    private static string NormalizeDisplayValue(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", parameterName);
        }

        return value.Trim();
    }

    private static string? NormalizeOptionalCode(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToUpperInvariant();
    }

    private static string? NormalizeOptionalDisplayValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
