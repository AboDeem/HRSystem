using SMIT.HR.Domain.Common;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Domain.Payroll.BankExports;

public sealed class BankExportBatch : AuditableEntity
{
    private readonly List<BankExportLine> _lines = new();

    private BankExportBatch()
    {
    }

    private BankExportBatch(
        Guid payrollRunId,
        Guid? wpsFileId,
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
        string? bankName,
        string? bankCode,
        string exportFileName,
        string exportFormat,
        DateTime generatedAtUtc,
        Guid? generatedByUserId,
        string? notes,
        IEnumerable<BankExportLine> lines)
    {
        ValidateRequiredId(payrollRunId, nameof(payrollRunId));
        ValidateRequiredId(payrollPeriodId, nameof(payrollPeriodId));

        if (wpsFileId == Guid.Empty)
        {
            throw new ArgumentException("WPS file identifier cannot be empty when provided.", nameof(wpsFileId));
        }

        PayrollRunId = payrollRunId;
        WpsFileId = wpsFileId;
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
        BankName = NormalizeOptionalDisplayValue(bankName);
        BankCode = NormalizeOptionalCode(bankCode);
        ExportFileName = NormalizeDisplayValue(exportFileName, nameof(exportFileName));
        ExportFormat = NormalizeCode(exportFormat, nameof(exportFormat));
        Status = BankExportBatchStatus.Generated;
        GeneratedAtUtc = generatedAtUtc;
        GeneratedByUserId = generatedByUserId;
        Notes = NormalizeOptionalDisplayValue(notes);
        IsActive = true;
        ReplaceLines(lines);
    }

    public Guid PayrollRunId { get; private set; }

    public Guid? WpsFileId { get; private set; }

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

    public string? BankName { get; private set; }

    public string? BankCode { get; private set; }

    public string ExportFileName { get; private set; } = string.Empty;

    public string ExportFormat { get; private set; } = string.Empty;

    public BankExportBatchStatus Status { get; private set; }

    public DateTime GeneratedAtUtc { get; private set; }

    public Guid? GeneratedByUserId { get; private set; }

    public int TotalEmployees { get; private set; }

    public decimal TotalAmount { get; private set; }

    public string? Notes { get; private set; }

    public bool IsActive { get; private set; }

    public IReadOnlyCollection<BankExportLine> Lines => _lines;

    public static BankExportBatch Create(
        Guid payrollRunId,
        Guid? wpsFileId,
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
        string? bankName,
        string? bankCode,
        string exportFileName,
        string exportFormat,
        DateTime generatedAtUtc,
        Guid? generatedByUserId,
        string? notes,
        IEnumerable<BankExportLine> lines)
    {
        return new BankExportBatch(
            payrollRunId,
            wpsFileId,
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
            bankName,
            bankCode,
            exportFileName,
            exportFormat,
            generatedAtUtc,
            generatedByUserId,
            notes,
            lines);
    }

    public void MarkDownloaded()
    {
        if (Status == BankExportBatchStatus.Cancelled)
        {
            throw new InvalidOperationException("Cancelled bank export batches cannot be marked as downloaded.");
        }

        Status = BankExportBatchStatus.Downloaded;
    }

    public void Cancel()
    {
        if (Status == BankExportBatchStatus.Downloaded)
        {
            throw new InvalidOperationException("Downloaded bank export batches cannot be cancelled.");
        }

        Status = BankExportBatchStatus.Cancelled;
        IsActive = false;
    }

    private void ReplaceLines(IEnumerable<BankExportLine> lines)
    {
        var lineList = lines.ToList();
        if (lineList.Count == 0)
        {
            throw new ArgumentException("Bank export batch requires at least one line.", nameof(lines));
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
