using SMIT.HR.Domain.Common;
using SMIT.HR.Domain.Employees.Enums;

namespace SMIT.HR.Domain.Payroll.Wps;

public sealed class WpsFileLine : AuditableEntity
{
    private WpsFileLine()
    {
    }

    private WpsFileLine(
        Guid employeeId,
        string employeeNumber,
        string employeeNameEnglish,
        string employeeNameArabic,
        DocumentType identityDocumentType,
        string identityDocumentNumber,
        string bankName,
        string iban,
        decimal netSalary,
        decimal basicSalary,
        decimal housingAllowance,
        decimal totalEarnings,
        decimal totalDeductions,
        DateOnly payrollPeriodStartDate,
        DateOnly payrollPeriodEndDate,
        string? notes,
        string? validationErrors)
    {
        ValidateRequiredId(employeeId, nameof(employeeId));
        ValidateAmount(netSalary, nameof(netSalary));
        ValidateAmount(basicSalary, nameof(basicSalary));
        ValidateAmount(housingAllowance, nameof(housingAllowance));
        ValidateAmount(totalEarnings, nameof(totalEarnings));
        ValidateAmount(totalDeductions, nameof(totalDeductions));

        EmployeeId = employeeId;
        EmployeeNumber = NormalizeCode(employeeNumber, nameof(employeeNumber));
        EmployeeNameEnglish = NormalizeDisplayValue(employeeNameEnglish, nameof(employeeNameEnglish));
        EmployeeNameArabic = NormalizeDisplayValue(employeeNameArabic, nameof(employeeNameArabic));
        IdentityDocumentType = identityDocumentType;
        IdentityDocumentNumber = NormalizeCode(identityDocumentNumber, nameof(identityDocumentNumber));
        BankName = NormalizeDisplayValue(bankName, nameof(bankName));
        Iban = NormalizeCode(iban, nameof(iban));
        NetSalary = netSalary;
        BasicSalary = basicSalary;
        HousingAllowance = housingAllowance;
        TotalEarnings = totalEarnings;
        TotalDeductions = totalDeductions;
        PayrollPeriodStartDate = payrollPeriodStartDate;
        PayrollPeriodEndDate = payrollPeriodEndDate;
        Notes = NormalizeOptionalDisplayValue(notes);
        ValidationErrors = NormalizeOptionalDisplayValue(validationErrors);
    }

    public Guid WpsFileId { get; private set; }

    public Guid EmployeeId { get; private set; }

    public string EmployeeNumber { get; private set; } = string.Empty;

    public string EmployeeNameEnglish { get; private set; } = string.Empty;

    public string EmployeeNameArabic { get; private set; } = string.Empty;

    public DocumentType IdentityDocumentType { get; private set; }

    public string IdentityDocumentNumber { get; private set; } = string.Empty;

    public string BankName { get; private set; } = string.Empty;

    public string Iban { get; private set; } = string.Empty;

    public decimal NetSalary { get; private set; }

    public decimal BasicSalary { get; private set; }

    public decimal HousingAllowance { get; private set; }

    public decimal TotalEarnings { get; private set; }

    public decimal TotalDeductions { get; private set; }

    public DateOnly PayrollPeriodStartDate { get; private set; }

    public DateOnly PayrollPeriodEndDate { get; private set; }

    public string? Notes { get; private set; }

    public string? ValidationErrors { get; private set; }

    public static WpsFileLine Create(
        Guid employeeId,
        string employeeNumber,
        string employeeNameEnglish,
        string employeeNameArabic,
        DocumentType identityDocumentType,
        string identityDocumentNumber,
        string bankName,
        string iban,
        decimal netSalary,
        decimal basicSalary,
        decimal housingAllowance,
        decimal totalEarnings,
        decimal totalDeductions,
        DateOnly payrollPeriodStartDate,
        DateOnly payrollPeriodEndDate,
        string? notes,
        string? validationErrors)
    {
        return new WpsFileLine(
            employeeId,
            employeeNumber,
            employeeNameEnglish,
            employeeNameArabic,
            identityDocumentType,
            identityDocumentNumber,
            bankName,
            iban,
            netSalary,
            basicSalary,
            housingAllowance,
            totalEarnings,
            totalDeductions,
            payrollPeriodStartDate,
            payrollPeriodEndDate,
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
            throw new ArgumentException("WPS line amounts must be zero or greater.", parameterName);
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
