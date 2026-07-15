using SMIT.HR.Domain.Common;

namespace SMIT.HR.Domain.Payroll.BankExports;

public sealed class BankExportLine : AuditableEntity
{
    private BankExportLine()
    {
    }

    private BankExportLine(
        Guid employeeId,
        string employeeNumber,
        string employeeNameEnglish,
        string employeeNameArabic,
        string bankName,
        string iban,
        decimal netSalary,
        DateOnly payrollPeriodStartDate,
        DateOnly payrollPeriodEndDate,
        string paymentReference,
        string? notes,
        string? validationErrors)
    {
        ValidateRequiredId(employeeId, nameof(employeeId));
        ValidateAmount(netSalary, nameof(netSalary));

        EmployeeId = employeeId;
        EmployeeNumber = NormalizeCode(employeeNumber, nameof(employeeNumber));
        EmployeeNameEnglish = NormalizeDisplayValue(employeeNameEnglish, nameof(employeeNameEnglish));
        EmployeeNameArabic = NormalizeDisplayValue(employeeNameArabic, nameof(employeeNameArabic));
        BankName = NormalizeDisplayValue(bankName, nameof(bankName));
        Iban = NormalizeCode(iban, nameof(iban));
        NetSalary = netSalary;
        PayrollPeriodStartDate = payrollPeriodStartDate;
        PayrollPeriodEndDate = payrollPeriodEndDate;
        PaymentReference = NormalizeCode(paymentReference, nameof(paymentReference));
        Notes = NormalizeOptionalDisplayValue(notes);
        ValidationErrors = NormalizeOptionalDisplayValue(validationErrors);
    }

    public Guid BankExportBatchId { get; private set; }

    public Guid EmployeeId { get; private set; }

    public string EmployeeNumber { get; private set; } = string.Empty;

    public string EmployeeNameEnglish { get; private set; } = string.Empty;

    public string EmployeeNameArabic { get; private set; } = string.Empty;

    public string BankName { get; private set; } = string.Empty;

    public string Iban { get; private set; } = string.Empty;

    public decimal NetSalary { get; private set; }

    public DateOnly PayrollPeriodStartDate { get; private set; }

    public DateOnly PayrollPeriodEndDate { get; private set; }

    public string PaymentReference { get; private set; } = string.Empty;

    public string? Notes { get; private set; }

    public string? ValidationErrors { get; private set; }

    public static BankExportLine Create(
        Guid employeeId,
        string employeeNumber,
        string employeeNameEnglish,
        string employeeNameArabic,
        string bankName,
        string iban,
        decimal netSalary,
        DateOnly payrollPeriodStartDate,
        DateOnly payrollPeriodEndDate,
        string paymentReference,
        string? notes,
        string? validationErrors)
    {
        return new BankExportLine(
            employeeId,
            employeeNumber,
            employeeNameEnglish,
            employeeNameArabic,
            bankName,
            iban,
            netSalary,
            payrollPeriodStartDate,
            payrollPeriodEndDate,
            paymentReference,
            notes,
            validationErrors);
    }

    private static void ValidateRequiredId(Guid value, string parameterName)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("Identifier is required.", parameterName);
        }
    }

    private static void ValidateAmount(decimal amount, string parameterName)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Bank export line amounts must be zero or greater.", parameterName);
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

    private static string? NormalizeOptionalDisplayValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
